using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace stage
{
    /// <summary>
    /// 壁の破片を自動削除するクラス
    /// フェードアウト効果を適用してから破片を削除
    /// 
    /// 【引継ぎ用説明】
    /// BreakWallから呼び出され、破片のアルファフェード→削除処理を実行
    /// 
    /// 【使用方法】
    /// GetComponent<AutoFlagmentDelete>().StartAutoDelete(0.5f, 1.0f);
    ///  → 0.5秒待機 → 1.0秒かけてフェードアウト → 削除
    /// 
    /// 【パフォーマンス最適化】
    /// - MaterialPropertyBlockで新しいマテリアルを作らずプロパティ更新
    /// - シェーダープロパティIDをstaticキャッシュ
    /// - レンダラーデータを事前キャッシュ
    /// 
    /// 【対応シェーダー】
    /// - Standard（_BaseColor）
    /// - Toon（_MainColor、_ShadeColor等）
    /// 
    /// 【フェード計算】
    /// アルファ値を1 → 0へ線形補間
    /// </summary>
    public class AutoFlagmentDelete : MonoBehaviour
    {
        /// <summary>
        /// レンダラーとそのプロパティをキャッシュする構造体
        /// </summary>
        private struct RendererData
        {
            public Renderer renderer;
            public MaterialPropertyBlock propertyBlock;
            public int colorPropertyId;
            public Color startColor;
            public bool supportsAlpha;
        }

        // キャッシュされたレンダラーデータのリスト
        private List<RendererData> m_cachedRendererData;
        // 初期化済みフラグ
        private bool m_isInitialized = false;
        // アルファフェードが使用可能かどうか
        private bool m_canUseAlphaFade = false;
        // 実行中のコルーチン参照
        private Coroutine m_fadeCoroutine = null;
        // 破棄中フラグ
        private bool m_isDestroying = false;

        // シェーダープロパティIDをキャッシュ（パフォーマンス向上）
        private static readonly int s_BaseColorID = Shader.PropertyToID("_BaseColor");
        private static readonly int s_ColorID = Shader.PropertyToID("_Color");
        // Toonシェーダー用の追加プロパティ
        private static readonly int s_MainColorID = Shader.PropertyToID("_MainColor");
        private static readonly int s_TintColorID = Shader.PropertyToID("_TintColor");
        private static readonly int s_ShadeColorID = Shader.PropertyToID("_ShadeColor");
        private static readonly int s_OutlineColorID = Shader.PropertyToID("_OutlineColor");

        /// <summary>
        /// 自動削除を開始
        /// </summary>
        /// <param name="startFadeTime">フェード開始までの待機時間</param>
        /// <param name="fadeDuration">フェードの継続時間</param>
        public void StartAutoDelete(float startFadeTime, float fadeDuration)
        {
            if (m_isDestroying) return;
            
            // 既存のコルーチンがあれば停止
            if (m_fadeCoroutine != null)
            {
                StopCoroutine(m_fadeCoroutine);
            }
            
            m_fadeCoroutine = StartCoroutine(FadeAndDelete(startFadeTime, fadeDuration));
        }

        /// <summary>
        /// マテリアルの事前初期化
        /// レンダラーとプロパティブロックを作成
        /// </summary>
        private void PreInitializeMaterials()
        {
            if (m_isInitialized || m_isDestroying) return;

            var renderers = GetComponentsInChildren<Renderer>();
            m_cachedRendererData = new List<RendererData>(renderers.Length);
            m_canUseAlphaFade = false;

            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (r == null) continue;

                // sharedMaterialを使用して元のマテリアルを取得
                var sharedMat = r.sharedMaterial;
                if (sharedMat == null) continue;

                // カラープロパティIDを取得
                int colorPropId = GetColorPropertyID(sharedMat);
                if (colorPropId == 0) continue;

                var propBlock = new MaterialPropertyBlock();
                r.GetPropertyBlock(propBlock);
                
                // 開始カラーを取得
                Color startColor;
                if (propBlock.isEmpty)
                {
                    startColor = sharedMat.GetColor(colorPropId);
                }
                else
                {
                    startColor = propBlock.GetColor(colorPropId);
                }

                // マテリアルが透明度をサポートするかチェック（インスタンス化して設定）
                bool supportsAlpha = TrySetMaterialTransparent(r);
                if (supportsAlpha)
                {
                    m_canUseAlphaFade = true;
                }

                var rendererData = new RendererData
                {
                    renderer = r,
                    propertyBlock = propBlock,
                    colorPropertyId = colorPropId,
                    startColor = startColor,
                    supportsAlpha = supportsAlpha
                };
                m_cachedRendererData.Add(rendererData);
            }

            m_isInitialized = true;
        }

        /// <summary>
        /// マテリアルからカラープロパティIDを取得
        /// </summary>
        private int GetColorPropertyID(Material mat)
        {
            // 一般的なプロパティ
            if (mat.HasProperty(s_BaseColorID))
                return s_BaseColorID;
            else if (mat.HasProperty(s_ColorID))
                return s_ColorID;
            // Toonシェーダー用プロパティ
            else if (mat.HasProperty(s_MainColorID))
                return s_MainColorID;
            else if (mat.HasProperty(s_TintColorID))
                return s_TintColorID;
            else if (mat.HasProperty(s_ShadeColorID))
                return s_ShadeColorID;
            
            return 0;
        }

        /// <summary>
        /// フェードアウトして削除するコルーチン
        /// </summary>
        private IEnumerator FadeAndDelete(float startDelay, float fadeDur)
        {
            // 開始遅延
            yield return new WaitForSeconds(startDelay);

            if (m_isDestroying) yield break;

            PreInitializeMaterials();

            // 影とライトプローブを無効化（パフォーマンス向上）
            if (m_cachedRendererData != null && m_cachedRendererData.Count > 0)
            {
                int count = m_cachedRendererData.Count;
                for (int i = 0; i < count; i++)
                {
                    var data = m_cachedRendererData[i];
                    if (data.renderer != null)
                    {
                        data.renderer.shadowCastingMode = ShadowCastingMode.Off;
                        data.renderer.receiveShadows = false;
                        data.renderer.lightProbeUsage = LightProbeUsage.Off;
                    }
                }
            }

            // レンダラーが存在しない場合は即削除
            if (m_cachedRendererData == null || m_cachedRendererData.Count == 0)
            {
                SafeDestroy();
                yield break;
            }

            // フェードアウト処理
            float elapsed = 0f;
            int dataCount = m_cachedRendererData.Count;
            Color tempColor = Color.white;
            Vector3 startScale = transform.localScale;

            while (elapsed < fadeDur && !m_isDestroying)
            {
                elapsed += Time.deltaTime;
                float t = 1f - Mathf.Clamp01(elapsed / fadeDur);

                // アルファフェードが使用可能な場合、アルファ値を変更
                if (m_canUseAlphaFade)
                {
                    for (int i = 0; i < dataCount; i++)
                    {
                        var data = m_cachedRendererData[i];
                        if (data.renderer != null && data.supportsAlpha)
                        {
                            tempColor = data.startColor;
                            tempColor.a = t;
                            data.propertyBlock.SetColor(data.colorPropertyId, tempColor);
                            data.renderer.SetPropertyBlock(data.propertyBlock);
                        }
                    }
                }
                
                // スケールを縮小してフェードアウト（Toonシェーダー対策）
                if (!m_isDestroying)
                {
                    transform.localScale = startScale * t;
                }

                yield return null;
            }

            // フェード完了後、オブジェクトを削除
            SafeDestroy();
        }

        /// <summary>
        /// マテリアルを透明モードに設定（Rendererのインスタンスマテリアルを使用）
        /// </summary>
        /// <returns>透明度をサポートする場合はtrue</returns>
        private bool TrySetMaterialTransparent(Renderer renderer)
        {
            if (renderer == null || renderer.sharedMaterial == null || renderer.sharedMaterial.shader == null) 
                return false;

            // sharedMaterialではなく、materialプロパティでインスタンスを取得
            // これにより、他のオブジェクトに影響を与えない
            Material mat = renderer.material;
            if (mat == null) return false;

            string shaderName = mat.shader.name.ToLower();
            
            // Toonシェーダーの場合は透明設定をスキップ
            if (shaderName.Contains("toon") || 
                shaderName.Contains("cel") || 
                shaderName.Contains("unitychan"))
            {
                return false;
            }

            // Standard Shaderの透過モード設定
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 3);
            }

            // ブレンドモードの設定
            if (mat.HasProperty("_SrcBlend") && mat.HasProperty("_DstBlend"))
            {
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            }

            // 深度書き込みを無効化
            if (mat.HasProperty("_ZWrite"))
            {
                mat.SetInt("_ZWrite", 0);
            }

            // シェーダーキーワードの設定
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

            // レンダーキューとタグの設定
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            mat.SetOverrideTag("RenderType", "Transparent");

            // URPシェーダー用の設定
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
            }

            if (mat.HasProperty("_Blend"))
            {
                mat.SetFloat("_Blend", 0f);
            }

            return true;
        }

        /// <summary>
        /// 安全にオブジェクトを破棄
        /// </summary>
        private void SafeDestroy()
        {
            if (m_isDestroying) return;
            
            m_isDestroying = true;
            
            // コルーチンを停止
            if (m_fadeCoroutine != null)
            {
                StopCoroutine(m_fadeCoroutine);
                m_fadeCoroutine = null;
            }
            
            // データをクリア
            if (m_cachedRendererData != null)
            {
                m_cachedRendererData.Clear();
                m_cachedRendererData = null;
            }
            
            // オブジェクトを削除
            Destroy(gameObject);
        }

        /// <summary>
        /// 破棄時のクリーンアップ
        /// </summary>
        private void OnDestroy()
        {
            m_isDestroying = true;
            
            // コルーチンを確実に停止
            if (m_fadeCoroutine != null)
            {
                StopCoroutine(m_fadeCoroutine);
                m_fadeCoroutine = null;
            }
            
            // キャッシュをクリア
            if (m_cachedRendererData != null)
            {
                m_cachedRendererData.Clear();
                m_cachedRendererData = null;
            }
        }
    }
}
