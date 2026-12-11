using UnityEngine;

/// <summary>
/// 個別のメニュー項目を表すScriptableObject
/// メニューの識別番号を保持
/// </summary>
[CreateAssetMenu(fileName = "MenuUnit", menuName = "Menu/MenuUnit", order = 2)]
public class MenuUnit : ScriptableObject
{
    [SerializeField]
    private int menuNo; // メニューの識別番号

    // メニュー番号のゲッター
    public int MenuNo { get { return menuNo; } private set { menuNo = value; } }
}
