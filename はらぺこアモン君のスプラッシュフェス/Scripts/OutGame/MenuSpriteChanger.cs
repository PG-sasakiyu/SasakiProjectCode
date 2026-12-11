using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// メニューのスプライト（色）を変更するクラス
/// 選択されたメニューの色を変更して視覚的なフィードバックを提供
/// </summary>
public class MenuSpriteChanger : MonoBehaviour
{
    [SerializeField]
    private MenuUnit menuUnit; // このメニューの識別情報

    [SerializeField]
    private MenuManager menuManager; // MenuManager参照をInspectorで設定

    [SerializeField]
    private Image menuImage; // 色を変更するImageコンポーネント

    /// <summary>
    /// イベント購読を開始
    /// </summary>
    private void OnEnable()
    {
        if (menuManager != null)
        {
            menuManager.OnMenuChanged += OnMenuChanged;
        }
    }

    /// <summary>
    /// イベント購読を解除
    /// </summary>
    private void OnDisable()
    {
        if (menuManager != null)
        {
            menuManager.OnMenuChanged -= OnMenuChanged;
        }
    }

    /// <summary>
    /// メニュー変更時の処理
    /// 自身が選択されている場合は色を変更
    /// </summary>
    /// <param name="selectedMenuNo">選択されたメニュー番号</param>
    private void OnMenuChanged(int selectedMenuNo)
    {
        if (menuUnit == null || menuImage == null) return;

        if (selectedMenuNo == menuUnit.MenuNo)
        {
            // 選択されている場合、黄色に変更
            menuImage.color = Color.yellow;
        }
        else
        {
            // 選択されていない場合、白色に戻す
            menuImage.color = Color.white;
        }
    }
}
