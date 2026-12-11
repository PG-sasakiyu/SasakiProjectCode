using UnityEngine;

/// <summary>
/// 壁のテクスチャを制御するクラス
/// 耐久値に応じてテクスチャを変更し、破壊時に非表示にする
/// 
/// 【引継ぎ用説明】
/// WallDurabilityManagerの耐久値変化に応じて、
/// DynamicTextureSetterのテクスチャを更新します。
/// 
/// 【使用方法】
/// var controller = new WallTextureController(textureSetters, breakWallSetting);
/// controller.UpdateTexture(durability);  // 耐久値に応じてテクスチャ更新
/// controller.HideTextureObjects();       // 壊れたら非表示
/// 
/// 【パラメータ説明】
/// - textureSetters: テクスチャを設定するコンポーネント配列
///   (複数のMeshRendererなど)
/// - setting: BreakWallSetting（テクスチャ定義を含む）
/// 
/// 【BreakWallTextureSettingの役割】
/// 耐久値 → テクスチャ のマッピングを定義
/// GetTexture(durability)で対応するテクスチャを返す
/// 
/// 【注意点】
/// - textureSettersがnullまたは空の場合は処理スキップ
/// - 全setterにnullチェック施行
/// </summary>
public class WallTextureController
{
    // テクスチャを設定するセッターの配列
    private readonly DynamicTextureSetter[] textureSetters;
    // 壁破壊設定への参照
    private readonly BreakWallSetting setting;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="textureSetters">テクスチャセッターの配列</param>
    /// <param name="setting">壁破壊設定</param>
    public WallTextureController(DynamicTextureSetter[] textureSetters, BreakWallSetting setting)
    {
        this.textureSetters = textureSetters;
        this.setting = setting;
    }

    /// <summary>
    /// 耐久値に応じてテクスチャを更新
    /// </summary>
    /// <param name="durability">現在の耐久値</param>
    public void UpdateTexture(int durability)
    {
        if (!ValidateComponents())
            return;

        var texture = setting.BreakWallTextureSetting.GetTexture(durability);
        Debug.Log($"WallTextureController: Setting texture for durability {durability}, texture exists={(texture != null)}");

        // 全てのテクスチャセッターに新しいテクスチャを設定
        int setterCount = textureSetters.Length;
        for (int i = 0; i < setterCount; i++)
        {
            var textureSetter = textureSetters[i];
            if (textureSetter != null)
            {
                textureSetter.SetTexture(texture);
            }
        }
    }

    /// <summary>
    /// テクスチャオブジェクトを非表示にする
    /// 壁破壊時に呼び出される
    /// </summary>
    public void HideTextureObjects()
    {
        if (textureSetters == null)
            return;

        int setterCount = textureSetters.Length;
        for (int i = 0; i < setterCount; i++)
        {
            var textureSetter = textureSetters[i];
            if (textureSetter != null)
            {
                textureSetter.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 必要なコンポーネントが設定されているか検証
    /// </summary>
    /// <returns>全て設定されている場合はtrue</returns>
    public bool ValidateComponents()
    {
        if (textureSetters == null || textureSetters.Length == 0)
        {
            Debug.LogError("WallTextureController: textureSetters is null or empty");
            return false;
        }

        if (setting == null)
        {
            Debug.LogError("WallTextureController: setting is null");
            return false;
        }

        if (setting.BreakWallTextureSetting == null)
        {
            Debug.LogError("WallTextureController: BreakWallTextureSetting is null");
            return false;
        }

        return true;
    }
}
