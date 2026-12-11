using UnityEngine;

/// <summary>
/// ランキングデータの取得とUI反映およびランク判定
/// </summary>
public class RankingManager : MonoBehaviour
{
    [SerializeField]
    private ScoreRanking m_scoreRanking = null;

    [SerializeField]
    private CoinCounterView[] m_coinCounterView = new CoinCounterView[ViewScore];

    private const int ViewScore = 6;

    /// <summary>
    /// 保持しているランキングスコアを各UIへ反映
    /// </summary>
    public void SetRankingData()
    {
        for (int i = 0; i < ViewScore; i++)
        {
            if (m_coinCounterView[i] != null)
            {
                m_coinCounterView[i].TransToUI((int)m_scoreRanking.GetRankingScore(i));
            }
        }
    }

    /// <summary>
    /// 現在のスコアが特定順位以上であるかの判定
    /// </summary>
    public bool IsRunkHigh()
    {
        return m_scoreRanking.CurrentScore >= (int)m_scoreRanking.GetRankingScore(4);
    }
}