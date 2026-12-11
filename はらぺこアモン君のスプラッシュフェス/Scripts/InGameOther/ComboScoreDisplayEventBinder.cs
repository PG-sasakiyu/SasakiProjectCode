internal sealed class ComboScoreDisplayEventBinder
{
    private readonly System.Action<CoinCounterState> m_onStateChanged;
    private readonly System.Action<int, int> m_onComboBreak;
    private readonly System.Action<float> m_onComboRemainTimeThresholdReached;

    public ComboScoreDisplayEventBinder(System.Action<CoinCounterState> onStateChanged, System.Action<int, int> onComboBreak, System.Action<float> onComboRemainTimeThresholdReached)
    {
        m_onStateChanged = onStateChanged;
        m_onComboBreak = onComboBreak;
        m_onComboRemainTimeThresholdReached = onComboRemainTimeThresholdReached;
    }

    public void Subscribe()
    {
        CoinCounter.StateChanged += m_onStateChanged;
        CoinCounter.ComboBreakEvent += m_onComboBreak;
        CoinCounter.ComboRemainTimeThresholdReached += m_onComboRemainTimeThresholdReached;
    }

    public void Unsubscribe()
    {
        CoinCounter.StateChanged -= m_onStateChanged;
        CoinCounter.ComboBreakEvent -= m_onComboBreak;
        CoinCounter.ComboRemainTimeThresholdReached -= m_onComboRemainTimeThresholdReached;
    }
}
