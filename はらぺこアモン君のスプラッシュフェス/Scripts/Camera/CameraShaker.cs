using UnityEngine;
using System.Collections;

/// <summary>
/// カメラを揺らすシングルトンクラス
/// 
/// 【引継ぎ用説明】
/// 壁破壊時やプレイヤーダメージ時などに、
/// カメラを揺らして衝撃表現を演出
/// 
/// 【使用方法】
/// CameraShaker.Instance.Shake(duration, magnitude, frequency);
/// 例：CameraShaker.Instance.Shake(0.3f, 0.1f, 10f);
///
/// 【パラメータ説明】
/// - duration: 揺れの継続時間（秒）
/// - magnitude: 揺れの大きさ
/// - frequency: 揺れの周波数（高いほど速い）
/// - useSmooth: trueでPerlinノイズ（滑らか）、falseで完全なランダム
/// 
/// 【実装のポイント】
/// 2つの揺れ方法をサポート：
/// - SmoothShake: Perlinノイズで自然な揺れ
/// - RandomShake: 完全なランダム揺れ
/// </summary>
public class CameraShaker : MonoBehaviour
{
    // シングルトンインスタンス
    private static CameraShaker instance;
    // 現在実行中の揺れコルーチン
    private Coroutine currentShake;
    // カメラの位置制御コンポーネント
    private CameraPositionControl cameraPositionControl;
    // 揺れのオフセット値をキャッシュ（GC削減）
    private Vector3 cachedOffset;
    // WaitForEndOfFrameをキャッシュ（GC削減）
    private WaitForEndOfFrame waitForEndOfFrame;

    /// <summary>
    /// シングルトンインスタンスの取得
    /// </summary>
    public static CameraShaker Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<CameraShaker>();
            }
            return instance;
        }
    }

    /// <summary>
    /// 初期化処理
    /// シングルトンの設定と必要なコンポーネントの取得
    /// </summary>
    private void Awake()
    {
        // 既にインスタンスが存在する場合は破棄
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }
        instance = this;
        cameraPositionControl = GetComponent<CameraPositionControl>();
        waitForEndOfFrame = new WaitForEndOfFrame();
    }

    /// <summary>
    /// 画面揺らしを実行
    /// </summary>
    /// <param name="duration">継続時間（秒）</param>
    /// <param name="magnitude">揺れの大きさ</param>
    /// <param name="frequency">揺れの周波数</param>
    /// <param name="useSmooth">Perlinノイズを使用するか</param>
    public void Shake(float duration, float magnitude, float frequency = 10f, bool useSmooth = true)
    {
        // 既に揺れが実行中の場合は停止
        if (currentShake != null)
        {
            StopCoroutine(currentShake);
        }

        // 揺れのタイプに応じてコルーチンを開始
        if (useSmooth)
        {
            currentShake = StartCoroutine(SmoothShakeCoroutine(duration, magnitude, frequency));
        }
        else
        {
            currentShake = StartCoroutine(RandomShakeCoroutine(duration, magnitude));
        }
    }

    /// <summary>
    /// Perlinノイズを使用した滑らかな揺れ
    /// より自然で滑らかな揺れを実現
    /// </summary>
    private IEnumerator SmoothShakeCoroutine(float duration, float magnitude, float frequency)
    {
        float elapsedTime = 0f;
        // Perlinノイズのシード値をランダムに設定
        float seed = Random.Range(0f, 100f);

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            // 経過時間の割合を計算（0～1）
            float t = elapsedTime / duration;
            // 時間経過とともに揺れを減衰
            float dampingFactor = 1f - t;

            // Perlinノイズで滑らかな揺れを生成（-1～1の範囲に正規化）
            float noiseX = (Mathf.PerlinNoise(seed + elapsedTime * frequency, 0f) - 0.5f) * 2f;
            float noiseY = (Mathf.PerlinNoise(seed + elapsedTime * frequency, 1000f) - 0.5f) * 2f;

            // オフセット値を計算（減衰を適用）
            cachedOffset.x = noiseX * magnitude * dampingFactor;
            cachedOffset.y = noiseY * magnitude * dampingFactor;
            cachedOffset.z = 0f;
            
            // カメラにオフセットを適用
            if (cameraPositionControl != null)
            {
                cameraPositionControl.SetShakeOffset(cachedOffset);
            }

            yield return waitForEndOfFrame;
        }

        // 揺れ終了後、オフセットをリセット
        if (cameraPositionControl != null)
        {
            cameraPositionControl.ResetShakeOffset();
        }
        currentShake = null;
    }

    /// <summary>
    /// ランダムな揺れ
    /// よりハードで激しい揺れを実現
    /// </summary>
    private IEnumerator RandomShakeCoroutine(float duration, float magnitude)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            // 経過時間の割合を計算（0～1）
            float t = elapsedTime / duration;
            // 時間経過とともに揺れを減衰
            float dampingFactor = 1f - t;

            // ランダムな方向を生成（-1～1の範囲）
            float randomX = Random.Range(-1f, 1f);
            float randomY = Random.Range(-1f, 1f);

            // オフセット値を計算（減衰を適用）
            cachedOffset.x = randomX * magnitude * dampingFactor;
            cachedOffset.y = randomY * magnitude * dampingFactor;
            cachedOffset.z = 0f;
            
            // カメラにオフセットを適用
            if (cameraPositionControl != null)
            {
                cameraPositionControl.SetShakeOffset(cachedOffset);
            }

            yield return waitForEndOfFrame;
        }

        // 揺れ終了後、オフセットをリセット
        if (cameraPositionControl != null)
        {
            cameraPositionControl.ResetShakeOffset();
        }
        currentShake = null;
    }

    /// <summary>
    /// 現在の揺れを停止
    /// </summary>
    public void StopShake()
    {
        if (currentShake != null)
        {
            StopCoroutine(currentShake);
            // オフセットをリセット
            if (cameraPositionControl != null)
            {
                cameraPositionControl.ResetShakeOffset();
            }
            currentShake = null;
        }
    }
}
