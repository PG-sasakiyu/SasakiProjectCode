using System.Collections.Generic;

/// <summary>
/// メニュー階層の管理を行うクラス
/// 階層の遷移履歴を保持し、親メニューへの戻り機能を提供
/// </summary>
public class MenuHierarchyManager
{
    private struct MenuState
    {
        public MenuData MenuData;
        public int SelectedMenuNo;

        public MenuState(MenuData menuData, int selectedMenuNo)
        {
            MenuData = menuData;
            SelectedMenuNo = selectedMenuNo;
        }
    }

    private Stack<MenuState> m_menuHistory = new Stack<MenuState>();
    private MenuData m_currentMenuData;
    private int m_currentSelectedNo;
    
    // 階層の最大深さ（デフォルト: 無制限）
    private int m_maxDepth = -1;

    /// <summary>
    /// 現在のメニューデータ
    /// </summary>
    public MenuData CurrentMenuData => m_currentMenuData;

    /// <summary>
    /// 現在選択されているメニュー番号
    /// </summary>
    public int CurrentSelectedNo => m_currentSelectedNo;

    /// <summary>
    /// 親メニューに戻れるか
    /// </summary>
    public bool CanGoBack => m_menuHistory.Count > 0;

    /// <summary>
    /// 現在の階層の深さ（0がルート）
    /// </summary>
    public int CurrentDepth => m_menuHistory.Count;

    /// <summary>
    /// 階層の最大深さを設定（-1で無制限）
    /// </summary>
    public void SetMaxDepth(int maxDepth)
    {
        m_maxDepth = maxDepth;
    }

    /// <summary>
    /// 初期化
    /// </summary>
    public void Initialize(MenuData rootMenuData, int initialSelectedNo)
    {
        m_currentMenuData = rootMenuData;
        m_currentSelectedNo = initialSelectedNo;
        m_menuHistory.Clear();
    }

    /// <summary>
    /// サブメニューに遷移（最大深さチェック付き）
    /// </summary>
    public bool EnterSubMenu(MenuData subMenuData)
    {
        // 最大深さチェック
        if (m_maxDepth >= 0 && m_menuHistory.Count >= m_maxDepth)
        {
            return false; // 遷移失敗
        }
        
        // 現在の状態を履歴に保存
        m_menuHistory.Push(new MenuState(m_currentMenuData, m_currentSelectedNo));
        
        // 新しいメニューに切り替え
        m_currentMenuData = subMenuData;
        m_currentSelectedNo = subMenuData.InitialMenuID;
        return true; // 遷移成功
    }

    /// <summary>
    /// 親メニューに戻る
    /// </summary>
    public bool TryReturnToParent(out MenuData parentMenuData, out int previousSelectedNo)
    {
        if (m_menuHistory.Count > 0)
        {
            var previousState = m_menuHistory.Pop();
            m_currentMenuData = previousState.MenuData;
            m_currentSelectedNo = previousState.SelectedMenuNo;
            
            parentMenuData = m_currentMenuData;
            previousSelectedNo = m_currentSelectedNo;
            return true;
        }
        
        parentMenuData = null;
        previousSelectedNo = 0;
        return false;
    }

    /// <summary>
    /// 選択番号を更新
    /// </summary>
    public void UpdateSelectedNo(int selectedNo)
    {
        m_currentSelectedNo = selectedNo;
    }

    /// <summary>
    /// ルートメニューまで一気に戻る
    /// </summary>
    public void ReturnToRoot(out MenuData rootMenuData, out int rootSelectedNo)
    {
        while (m_menuHistory.Count > 0)
        {
            var state = m_menuHistory.Pop();
            m_currentMenuData = state.MenuData;
            m_currentSelectedNo = state.SelectedMenuNo;
        }
        
        rootMenuData = m_currentMenuData;
        rootSelectedNo = m_currentSelectedNo;
    }
}
