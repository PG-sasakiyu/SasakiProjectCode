using UnityEngine;

/// <summary>
/// スコアの加算演出とUI更新制御
/// </summary>
public class PlayerScoreUpdate : MonoBehaviour
{
    [SerializeField]
    private ScoreRanking m_scoreRanking = null;

    [SerializeField]
    private float m_showScoreTime = 0.0f;

    [SerializeField]
    private CoinCounterView m_coinCounterView = null;

    private int m_viewScore = 0;
    private bool m_isShowScore = false;

    //小数点以下の切り捨てによる加算停止を防ぐための実数キャッシュ
    private float m_exactScore = 0f;

    /// <summary>
    /// フラグ監視による加算演出の実行
    /// </summary>
    private void FixedUpdate()
    {
        if (!m_isShowScore)
        {
            return;
        }

        UpdateScoreRoll();
    }

    /// <summary>
    /// 時間経過に基づくスコアの段階的加算とUI反映
    /// </summary>
    private void UpdateScoreRoll()
    {
        int targetScore = m_scoreRanking.CurrentScore;

        if (targetScore > m_viewScore)
        {
            float safeTime = Mathf.Max(m_showScoreTime, 0.01f);

            float addValue = (targetScore / safeTime) * Time.fixedDeltaTime;
            m_exactScore += addValue;
            m_viewScore = (int)m_exactScore;

            if (m_viewScore >= targetScore)
            {
                FinishScoreRoll(targetScore);
            }

            m_coinCounterView.TransToUI(m_viewScore);
        }
    }

    /// <summary>
    /// 演出終了時の数値補正と効果音の再生切り替え
    /// </summary>
    private void FinishScoreRoll(int targetScore)
    {
        m_viewScore = targetScore;
        m_isShowScore = false;

        SoundManager.Instance.OnStop((int)SoundManager.Sound.DrumRoll);
        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Cymbal);
    }

    /// <summary>
    /// 加算演出の開始と初期化
    /// </summary>
    public void StartScoreAdd()
    {
        m_isShowScore = true;
        m_exactScore = m_viewScore;
        m_scoreRanking.RankingUpdate(m_scoreRanking.CurrentScore);
    }
}