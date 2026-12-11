using System.Collections;
using UnityEngine;

/// <summary>
/// リザルト画面の進行管理と演出制御
/// </summary>
public class ResultManager : MonoBehaviour
{
    [SerializeField]
    private PlayerScoreUpdate m_playerScoreUpdate = null;

    [SerializeField]
    private RankingManager m_rankingManager = null;

    [SerializeField]
    private ResultPlayerAnimation m_resultPlayerAnimation = null;

    [SerializeField]
    private ScoreRanking m_scoreRanking = null;

    [SerializeField]
    private float[] m_waitForTime = new float[m_waitTimeCount];

    [SerializeField]
    private PlayCrackerEffect m_crackerEffect = null;

    [SerializeField]
    private static readonly int m_waitTimeCount = 10;

    private int m_currentWaitTimeIndex = 0;
    private bool m_isSetScoreDone = false;

    public bool SetScoreDone { get { return m_isSetScoreDone; } set { m_isSetScoreDone = value; } }

    /// <summary>
    /// リザルト演出の初期化と開始
    /// </summary>
    private void Start()
    {
        m_rankingManager.SetRankingData();

        m_currentWaitTimeIndex = 0;
        StartCoroutine(ResultCoroutine());
    }

    /// <summary>
    /// 時間経過に合わせた一連のリザルト演出シーケンス
    /// </summary>
    private IEnumerator ResultCoroutine()
    {
        yield return GetNextWait();
        StartScoreAddSequence();

        yield return GetNextWait();

        yield return GetNextWait();
        UpdateRankingSequence();

        yield return GetNextWait();
        CheckHighRankEffect();

        m_isSetScoreDone = true;
    }

    /// <summary>
    /// 次の待機時間を持つコルーチン命令の取得
    /// </summary>
    private WaitForSeconds GetNextWait()
    {
        float waitTime = 0f;
        if (m_currentWaitTimeIndex < m_waitForTime.Length)
        {
            waitTime = m_waitForTime[m_currentWaitTimeIndex];
            m_currentWaitTimeIndex++;
        }
        return new WaitForSeconds(waitTime);
    }

    /// <summary>
    /// スコア加算演出の開始
    /// </summary>
    private void StartScoreAddSequence()
    {
        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.DrumRoll);
        Debug.Log("Start Score Add");
        m_scoreRanking.StartScore();
        m_playerScoreUpdate.StartScoreAdd();
    }

    /// <summary>
    /// ランキングUIの更新と効果音再生
    /// </summary>
    private void UpdateRankingSequence()
    {
        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Ranking);
        m_rankingManager.SetRankingData();
    }

    /// <summary>
    /// 高ランク時の祝福エフェクトとアニメーション再生
    /// </summary>
    private void CheckHighRankEffect()
    {
        if (m_rankingManager.IsRunkHigh())
        {
            SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Cracker2);
            SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Cracker3);
            SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.BigClap);
            m_crackerEffect.PlayEffect();
            m_resultPlayerAnimation.PlayAnimation();
        }
    }
}