using UnityEngine;

/// <summary>
/// メニュー全体の構成と動作設定を管理するScriptableObject
/// メニューのレイアウト、入力制御、ループ設定などを定義
/// </summary>
[CreateAssetMenu(fileName = "MenuData", menuName = "Menu/MenuData", order = 1)]
public class MenuData : ScriptableObject
{
    [Header("メニュー構成")]
    [Tooltip("メニューがいくつあるか")]
    [SerializeField] private int menuAmount;
    [Tooltip("メニューが1行に何個あるか")]
    [SerializeField] private int menuInRow;
    [Tooltip("最初に選択されているメニューのID")]
    [SerializeField] private int initialMenuID;

    [Space]
    [Header("入力制御")]
    [Tooltip("上下入力によるメニューの変更を禁止するかどうか")]
    [SerializeField] private bool prohibitVerticalChange;
    [Tooltip("左右入力によるメニューの変更を禁止するかどうか")]
    [SerializeField] private bool prohibitHorizontalChange;

    [Space]
    [Header("ループ設定")]
    [Tooltip("上下ループするかどうか")]
    [SerializeField] private bool verticalLoop;
    [Tooltip("左右ループするかどうか")]
    [SerializeField] private bool horizontalLoop;
    [Tooltip("先頭と最後のループをするかどうか")]
    [SerializeField] private bool endToEndLoop;

    [Space]
    [Header("コマンド・スティック設定")]
    [Tooltip("メニュー一覧")]
    [SerializeField] private MenuCommandBase[] menuCommands;
    [Tooltip("スティックが倒されたとみなす閾値")]
    [SerializeField] float stickThreshold = 0.5f;
    [Tooltip("スティックを倒し続けたときの増減間隔")]
    [SerializeField] float stickHoldInterval = 0.5f;

    // 以下、各プロパティのゲッター
    public int MenuAmount { get { return menuAmount; } private set { menuAmount = value; } }
    public int MenuInRow { get { return menuInRow; } private set { menuInRow = value; } }
    public int InitialMenuID { get { return initialMenuID; } private set { initialMenuID = value; } }
    public bool ProhibitVerticalChange { get { return prohibitVerticalChange; } private set { prohibitVerticalChange = value; } }
    public bool ProhibitHorizontalChange { get { return prohibitHorizontalChange; } private set { prohibitHorizontalChange = value; } }
    public bool VerticalLoop { get { return verticalLoop; } private set { verticalLoop = value; } }
    public bool HorizontalLoop { get { return horizontalLoop; } private set { horizontalLoop = value; } }
    public bool EndToEndLoop { get { return endToEndLoop; } private set { endToEndLoop = value; } }
    public MenuCommandBase[] MenuCommands { get { return menuCommands; } private set { menuCommands = value; } }
    public float StickThreshold { get { return stickThreshold; } private set { stickThreshold = value; } }
    public float StickHoldInterval { get { return stickHoldInterval; } private set { stickHoldInterval = value; } }
}
