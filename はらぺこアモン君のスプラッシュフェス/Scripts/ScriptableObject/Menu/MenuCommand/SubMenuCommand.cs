using UnityEngine;

/// <summary>
/// サブメニューへの遷移を行うコマンド
/// </summary>
[CreateAssetMenu(fileName = "SubMenuCommand", menuName = "Menu/SubMenuCommand")]
public class SubMenuCommand : MenuCommandBase
{
    [SerializeField] 
    [Tooltip("遷移先のサブメニューデータ")]
    private MenuData m_subMenuData;

    public MenuData SubMenuData => m_subMenuData;

    public override void Execute()
    {
        // 実際の遷移処理はMenuManagerで行う
        // このメソッドは MenuManager が SubMenuCommand を判定するために使用
    }
}
