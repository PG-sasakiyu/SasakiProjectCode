using UnityEngine;

/// <summary>
/// レベルアップポップアップの管理クラス
/// プレイヤーがレベルアップした際にポップアップを表示
/// </summary>
public class LevelUpPopupController : MonoBehaviour, IStartTask
{
    [SerializeField]
    private PopupView m_popupView;
    [SerializeField]
    private Sprite m_levelUpSprite;
    [SerializeField]
    private Vector2 m_popupSize = new Vector2(100, 100);
    [SerializeField]
    private Vector2 m_startPointOffset = new Vector2(0, 50);
    [SerializeField]
    private Vector2 m_endPointOffset = new Vector2(0, 100);
    [SerializeField]
    private float m_moveSpeed = 50.0f;
    [SerializeField]
    private float m_stayDuration = 1.0f;

    private PlayerState m_playerState;

    public int StartOrder => 5;

    /// <summary>
    /// ゲーム開始時の初期化処理
    /// PlayerStateを取得しPopupViewを初期化、レベルアップイベントに登録
    /// </summary>
    public void OnStartTask(GameObject context)
    {
        OnGameStart();
    }

    public void OnGameStart()
    {
        m_playerState = FindFirstObjectByType<PlayerState>();
        if (m_playerState == null)
        {
            return;
        }

        if (m_popupView != null)
        {
            m_popupView.Initialize();
        }

        CoinCounter.LevelUpEvent += OnLevelUp;
    }

    private void OnDestroy()
    {
        CoinCounter.LevelUpEvent -= OnLevelUp;
    }

    /// <summary>
    /// レベルアップイベント時のコールバック
    /// プレイヤーの位置にレベルアップポップアップを表示
    /// </summary>
    private void OnLevelUp(int score)
    {
        if (m_popupView == null || m_playerState == null || m_levelUpSprite == null)
        {
            return;
        }

        Vector3 playerPosition = m_playerState.SelfPosition();
        m_popupView.ShowPopup(
            m_levelUpSprite,
            m_popupSize,
            playerPosition,
            m_startPointOffset,
            m_endPointOffset,
            m_moveSpeed,
            m_stayDuration);
    }
}
