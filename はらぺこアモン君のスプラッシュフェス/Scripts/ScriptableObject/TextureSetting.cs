using UnityEngine;

/// <summary>
/// テクスチャ（マテリアル）の配列を管理するScriptableObject
/// インデックスでテクスチャを取得可能
/// </summary>
[CreateAssetMenu(fileName = "TextureSetting", menuName = "ViewSetting/TextureSetting", order = 1)]
public class TextureSetting : ScriptableObject
{
    [Tooltip("テクスチャ一覧")]
    [SerializeField]
    private Material[] textures;

    /// <summary>
    /// インデックスでテクスチャを取得
    /// </summary>
    /// <param name="index">取得するテクスチャのインデックス</param>
    /// <returns>指定されたインデックスのマテリアル（範囲外の場合はnull）</returns>
    public Material GetTexture(int index)
    {
        if (index < 0 || index >= textures.Length)
        {
            Debug.LogWarning("Invalid texture index: " + index);
            return null;
        }
        return textures[index];
    }
}
