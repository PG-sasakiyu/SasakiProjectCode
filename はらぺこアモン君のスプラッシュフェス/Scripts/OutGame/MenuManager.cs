using System;
using UnityEngine;

public class MenuManager : MonoBehaviour, IStartTask
{
    [SerializeField]
    private MenuData m_menuData;

    private ControllerManager m_controllerManager;

    [SerializeField]
    [Tooltip("メニューを初期状態でアクティブにするか（ゲームプレイシーンではfalseに設定）")]
    private bool m_isMenuInitialActive = true;

    [SerializeField]
    private bool m_canBack = true;

    [SerializeField]
    private bool m_canQuit = true;

    [SerializeField]
    [Tooltip("階層の最大深さ（-1で無制限）")]
    private int m_maxHierarchyDepth = -1;
    
    [SerializeField]
    [Tooltip("ポーズメニューとして使用する場合のトグルキー")]
    private KeyCode m_pauseToggleKey = KeyCode.Escape;
    
    [SerializeField]
    [Tooltip("ポーズメニュー機能を有効にするか")]
    private bool m_enablePauseToggle = false;

    [SerializeField]
    [Tooltip("メニュー選択のデバッグログを表示するか")]
    private bool m_enableDebugLog = false;

    public event Action<int> OnMenuChanged;
    public event Action<int, MenuData> OnHierarchyChanged;

    /// <summary>メニュー選択が変更されたときに発火（SE: カーソル移動音用）</summary>
    public event Action OnMenuSelect;
    
    /// <summary>決定ボタンが押されたときに発火（SE: 決定音用）</summary>
    public event Action OnMenuDecide;
    
    /// <summary>キャンセル/戻るボタンが押されたときに発火（SE: キャンセル音用）</summary>
    public event Action OnMenuCancel;
    
    /// <summary>メニューが開かれたときに発火（SE: メニューオープン音用）</summary>
    public event Action OnMenuOpen;
    
    /// <summary>メニューが閉じられたときに発火（SE: メニュークローズ音用）</summary>
    public event Action OnMenuClose;
    
    /// <summary>サブメニューに入ったときに発火（SE: 階層移動音用）</summary>
    public event Action OnSubMenuEnter;

    private int m_selectedMenuNo;
    private float m_stickHoldTimer = 0f;
    private bool isMenuActive;

    private MenuHierarchyManager m_hierarchyManager;
    private IMenuInputProvider m_inputProvider;
    private bool m_isInitialized = false;

    public int StartOrder => 3;

    private void Awake()
    {
        Debug.Log($"[MenuManager] Awake: GameObject = {gameObject.name}, DebugLog = {m_enableDebugLog}");
    }

    public void OnStartTask(GameObject context)
    {
        var controllerManager = context?.GetComponent<ControllerManager>();
        OnGameStart(controllerManager);
    }

    public void OnGameStart(ControllerManager controllerManager)
    {
        Debug.Log($"[MenuManager] OnGameStart called: ControllerManager = {(controllerManager != null ? "OK" : "NULL")}, MenuData = {(m_menuData != null ? "OK" : "NULL")}");
        
        m_controllerManager = controllerManager;

        m_hierarchyManager = new MenuHierarchyManager();
        m_hierarchyManager.Initialize(m_menuData, m_menuData.InitialMenuID);
        m_hierarchyManager.SetMaxDepth(m_maxHierarchyDepth);

        m_inputProvider = new DefaultMenuInputProvider(controllerManager, m_menuData.StickThreshold);

        m_selectedMenuNo = m_menuData.InitialMenuID;
        m_isInitialized = true;
        OnMenuChanged?.Invoke(m_selectedMenuNo);
        LogMenuChange("OnGameStart");
        OnHierarchyChanged?.Invoke(0, m_menuData);
        isMenuActive = m_isMenuInitialActive;
    }

    private void ExecuteMenuAction()
    {
        
        var command = m_hierarchyManager.CurrentMenuData.MenuCommands[m_selectedMenuNo];

        OnMenuDecide?.Invoke();

        if (command is SubMenuCommand subMenuCommand)
        {
            LogMenuChange($"Execute: SubMenuCommand -> {subMenuCommand.SubMenuData?.name ?? "Unknown"}");
            if (m_hierarchyManager.EnterSubMenu(subMenuCommand.SubMenuData))
            {
                m_selectedMenuNo = m_hierarchyManager.CurrentSelectedNo;
                OnMenuChanged?.Invoke(m_selectedMenuNo);
                LogMenuChange("EnterSubMenu");
                OnHierarchyChanged?.Invoke(m_hierarchyManager.CurrentDepth, m_hierarchyManager.CurrentMenuData);
                OnSubMenuEnter?.Invoke();
                SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Select);
            }
        }
        else
        {
            LogMenuChange($"Execute: {command?.GetType().Name ?? "Unknown"} (Menu ID: {m_selectedMenuNo})");
            command.Execute();
        }
    }

    public void SetInputProvider(IMenuInputProvider inputProvider)
    {
        m_inputProvider = inputProvider;
    }

    private void Update()
    {
        if (!m_isInitialized)
        {
            Debug.LogWarning("[MenuManager] Update: Not initialized yet!");
            return;
        }

        if (m_enablePauseToggle && Input.GetKeyDown(m_pauseToggleKey))
        {
            SetMenuActive(!isMenuActive);
            Time.timeScale = isMenuActive ? 0f : 1f;
        }
        
        if (!isMenuActive) return;

        Vector2 inputDirection = m_inputProvider.GetMovementInput();
        HandleInput(inputDirection);
        HandleMenuDecision();

        if (m_canBack)
        {
            HandleMenuBack();
        }
        if (m_canQuit) 
        { 
           HandleGameQuit();
        }
    }

    private void HandleInput(Vector2 inputDirection)
    {
        int prevMenuNo = m_selectedMenuNo;
        int menuCount = m_hierarchyManager.CurrentMenuData.MenuCommands.Length;
        int menuInRow = m_hierarchyManager.CurrentMenuData.MenuInRow;

        if (TryHandleVerticalInput(inputDirection, menuCount, menuInRow)) { }
        else if (TryHandleHorizontalInput(inputDirection, menuCount, menuInRow)) { }
        else
        {
            m_stickHoldTimer = m_hierarchyManager.CurrentMenuData.StickHoldInterval;
        }

        if (prevMenuNo != m_selectedMenuNo)
        {
            m_hierarchyManager.UpdateSelectedNo(m_selectedMenuNo);
            OnMenuChanged?.Invoke(m_selectedMenuNo);
            LogMenuChange("Input");
            OnMenuSelect?.Invoke();
        }
    }

    private bool TryHandleVerticalInput(Vector2 inputDirection, int menuCount, int menuInRow)
    {
        if (Mathf.Abs(inputDirection.y) <= m_hierarchyManager.CurrentMenuData.StickThreshold || m_hierarchyManager.CurrentMenuData.ProhibitVerticalChange)
            return false;

        m_stickHoldTimer += Time.unscaledDeltaTime;
        if (m_stickHoldTimer < m_hierarchyManager.CurrentMenuData.StickHoldInterval)
            return true;

        int nextMenuNo = m_selectedMenuNo + ((inputDirection.y > 0) ? -menuInRow : menuInRow);

        if (nextMenuNo < 0 || nextMenuNo >= menuCount)
        {
            if (m_hierarchyManager.CurrentMenuData.VerticalLoop)
            {
                int rowCount = Mathf.CeilToInt((float)menuCount / menuInRow);
                int col = m_selectedMenuNo % menuInRow;
                if (inputDirection.y > 0)
                {
                    int lastRowStart = (rowCount - 1) * menuInRow;
                    nextMenuNo = lastRowStart + col;
                    if (nextMenuNo >= menuCount) nextMenuNo = menuCount - 1;
                }
                else
                {
                    nextMenuNo = col;
                    if (nextMenuNo >= menuCount) nextMenuNo = menuCount - 1;
                }
            }
            else if (m_hierarchyManager.CurrentMenuData.EndToEndLoop)
            {
                nextMenuNo = (nextMenuNo < 0) ? menuCount - 1 : 0;
            }
            else
            {
                nextMenuNo = Mathf.Clamp(nextMenuNo, 0, menuCount - 1);
            }
        }

        m_selectedMenuNo = nextMenuNo;
        m_stickHoldTimer = 0f;
        return true;
    }

    private bool TryHandleHorizontalInput(Vector2 inputDirection, int menuCount, int menuInRow)
    {
        if (Mathf.Abs(inputDirection.x) <= m_hierarchyManager.CurrentMenuData.StickThreshold || m_hierarchyManager.CurrentMenuData.ProhibitHorizontalChange)
            return false;

        m_stickHoldTimer += Time.unscaledDeltaTime;
        if (m_stickHoldTimer < m_hierarchyManager.CurrentMenuData.StickHoldInterval)
            return true;

        int nextMenuNo = m_selectedMenuNo + ((inputDirection.x > 0) ? 1 : -1);

        bool isRowEdge = (m_selectedMenuNo % menuInRow == 0 && inputDirection.x < 0) ||
                         ((m_selectedMenuNo + 1) % menuInRow == 0 && inputDirection.x > 0);

        if (nextMenuNo < 0 || nextMenuNo >= menuCount || isRowEdge)
        {
            if (m_hierarchyManager.CurrentMenuData.HorizontalLoop)
            {
                int rowStart = (m_selectedMenuNo / menuInRow) * menuInRow;
                int rowEnd = Mathf.Min(rowStart + menuInRow - 1, menuCount - 1);
                nextMenuNo = (inputDirection.x > 0) ? rowStart : rowEnd;
            }
            else if (m_hierarchyManager.CurrentMenuData.EndToEndLoop)
            {
                nextMenuNo = (nextMenuNo < 0) ? menuCount - 1 : 0;
            }
            else
            {
                nextMenuNo = Mathf.Clamp(nextMenuNo, 0, menuCount - 1);
            }
        }

        m_selectedMenuNo = nextMenuNo;
        m_stickHoldTimer = 0f;
        return true;
    }

    private void HandleMenuDecision()
    {
        if (m_inputProvider.IsDecisionPressed())
        {
            ExecuteMenuAction();
        }
    }

    private void HandleMenuBack()
    {
        if (m_inputProvider.IsCancelPressed())
        {
            OnMenuCancel?.Invoke();
            
            if (m_hierarchyManager.TryReturnToParent(out MenuData parentMenuData, out int previousSelectedNo))
            {
                m_selectedMenuNo = previousSelectedNo;
                OnMenuChanged?.Invoke(m_selectedMenuNo);
                LogMenuChange("Back");
                OnHierarchyChanged?.Invoke(m_hierarchyManager.CurrentDepth, parentMenuData);
            }
        }
    }

    private void HandleGameQuit() {

        if (m_inputProvider.IsQuitPressed())
        {
            QuitGame();
        }
    }

    public void SetMenuActive(bool isActive)
    {
        bool wasActive = isMenuActive;
        isMenuActive = isActive;
        
        if (wasActive != isActive)
        {
            if (isActive)
            {
                OnMenuOpen?.Invoke();
            }
            else
            {
                OnMenuClose?.Invoke();
            }
        }
    }

    public void ReturnToRoot()
    {
        m_hierarchyManager.ReturnToRoot(out MenuData rootMenuData, out int rootSelectedNo);
        m_selectedMenuNo = rootSelectedNo;
        OnMenuChanged?.Invoke(m_selectedMenuNo);
        LogMenuChange("ReturnToRoot");
        OnHierarchyChanged?.Invoke(0, rootMenuData);

    }

    private void QuitGame() { 
        Debug.Log("[MenuManager] QuitGame called.");
        Application.Quit();
    }

    public int GetCurrentDepth() => m_hierarchyManager.CurrentDepth;

    private void LogMenuChange(string context)
    {
        if (m_enableDebugLog)
        {
            Debug.Log($"[MenuManager] {context}: Selected Menu ID = {m_selectedMenuNo}, Depth = {m_hierarchyManager.CurrentDepth}");
        }
    }
}
