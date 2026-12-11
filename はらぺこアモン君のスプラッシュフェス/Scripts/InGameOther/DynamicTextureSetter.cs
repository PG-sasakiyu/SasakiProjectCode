using UnityEngine;

/// <summary>
/// オブジェクトのテクスチャ（マテリアル）を動的に変更するクラス
/// 外部から呼び出してテクスチャを設定
/// </summary>
public class DynamicTextureSetter : MonoBehaviour
{
    // このオブジェクトのRendererコンポーネント
    private Renderer objectRenderer;
    private Material materialInstance;

    /// <summary>
    /// 初期化処理
    /// Rendererコンポーネントを取得
    /// </summary>
    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        
        if (objectRenderer == null)
        {
            Debug.LogError($"DynamicTextureSetter: Renderer not found on {gameObject.name}");
        }
    }

    /// <summary>
    /// テクスチャを設定
    /// </summary>
    /// <param name="material">設定するマテリアル</param>
    public void SetTexture(Material material)
    {
        if (objectRenderer == null)
        {
            Debug.LogError("DynamicTextureSetter: objectRenderer is null");
            return;
        }

        if (material == null)
        {
            Debug.LogError("DynamicTextureSetter: material parameter is null");
            return;
        }

        if (materialInstance != null)
        {
            Destroy(materialInstance);
            materialInstance = null;
        }

        materialInstance = new Material(material);
        objectRenderer.material = materialInstance;
    }

    private void OnDestroy()
    {
        if (materialInstance != null)
        {
            Destroy(materialInstance);
            materialInstance = null;
        }
    }
}
