using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// メニューマーカーの位置を制御するクラス
/// 選択されたメニューの位置にマーカーを移動
/// </summary>
public class MenuMarker: MonoBehaviour
{
    [SerializeField]
    private GameObject[] menuUserInterfaces; // メニューUIオブジェクトの配列

    [SerializeField]
    private MenuManager menuManager; // MenuManager参照をInspectorで設定

    [SerializeField]
    private Vector2 markerOffset = new Vector2(0.0f, 0.0f); // マーカーのオフセット位置

    [SerializeField]
    private Image markerImage; // マーカーのImageコンポーネント参照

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
    /// マーカーを選択されたメニューの位置に移動
    /// </summary>
    /// <param name="selectedMenuNo">選択されたメニュー番号</param>
    private void OnMenuChanged(int selectedMenuNo)
    {
        markerImage.rectTransform.position =
            menuUserInterfaces[selectedMenuNo].transform.position +
            new Vector3(markerOffset.x, markerOffset.y, 0.0f);
    }
}
