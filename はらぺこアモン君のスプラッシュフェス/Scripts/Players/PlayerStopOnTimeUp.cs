using UnityEngine;

public class PlayerStopOnTimeUp : MonoBehaviour, IStartTask
{
    [SerializeField]
    private TimerUIManager m_timerUIManager = null;

    private PlayerState m_playerState;
    private bool m_isSubscribed = false;

    public int StartOrder => 6;

    public void OnStartTask(GameObject context)
    {
        m_playerState = context?.GetComponent<PlayerState>();
    }

    public void OnGameStart(PlayerState playerState)
    {
        m_playerState = playerState;
    }

    private void OnEnable()
    {
        if (!m_isSubscribed)
        {
            InGameTimer.TimeUp += OnTimeUp;
            m_isSubscribed = true;
        }
    }

    private void OnDisable()
    {
        if (m_isSubscribed)
        {
            InGameTimer.TimeUp -= OnTimeUp;
            m_isSubscribed = false;
        }
    }

    private void OnTimeUp(bool isTimeUp)
    {
        if (m_playerState != null)
            m_playerState.SetCanMove(false);

        m_timerUIManager.SetFinishUI(true);
    }
}
