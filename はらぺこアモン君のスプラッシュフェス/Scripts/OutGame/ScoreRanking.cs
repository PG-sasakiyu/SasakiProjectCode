using System;
using UnityEngine;

/// <summary>
/// スコアランキングデータの保存と読み込み管理
/// </summary>
public class ScoreRanking : MonoBehaviour
{
    [SerializeField]
    private string m_rankingKey = null;

    [SerializeField]
    private int m_MaxSaveScore = 50;

    [SerializeField]
    private bool m_ResetScore = false;

    [SerializeField]
    private string m_setScore = null;

    private int m_currentScore = 0;

    public int CurrentScore { get { return m_currentScore; } set { m_currentScore = value; } }

    /// <summary>
    /// 現在のスコアの初期化
    /// </summary>
    public void StartScore()
    {
        m_currentScore = GameSessionData.FinalScore;
    }

    /// <summary>
    /// 新規スコアのランキング追加および保存
    /// </summary>
    public void RankingUpdate(int newScore)
    {
        if (string.IsNullOrEmpty(m_rankingKey))
        {
            Debug.LogError("ランキング名の指定がありません");
            return;
        }

        int[] currentRanking = GetRankingArray(m_setScore);

        //新しい配列に現在のランキングと新規スコアを結合
        int[] updatedRanking = new int[currentRanking.Length + 1];
        Array.Copy(currentRanking, updatedRanking, currentRanking.Length);
        updatedRanking[currentRanking.Length] = newScore;

        Array.Sort(updatedRanking);
        Array.Reverse(updatedRanking);

        //保存最大数を超過した要素を除外
        int saveCount = Mathf.Min(updatedRanking.Length, m_MaxSaveScore);
        string[] saveStrings = new string[saveCount];

        for (int i = 0; i < saveCount; i++)
        {
            saveStrings[i] = updatedRanking[i].ToString();
        }

        string uploadRanking = string.Join(",", saveStrings);
        PlayerPrefs.SetString(m_rankingKey, uploadRanking);
    }

    /// <summary>
    /// 指定順位のランキングスコア取得
    /// </summary>
    public float GetRankingScore(int number)
    {
        int[] ranking = GetRankingArray("0,0,0,0,0,0");

        if (number >= 0 && number < ranking.Length)
        {
            return ranking[number];
        }

        Debug.Log("指定のランキングを取得できませんでした");
        return 1;
    }

    /// <summary>
    /// 保存されているランキング文字列を整数配列に変換して取得
    /// </summary>
    private int[] GetRankingArray(string defaultValue)
    {
        string rankingText = PlayerPrefs.GetString(m_rankingKey, defaultValue);
        string[] splitText = rankingText.Split(',');
        int[] rankingInt = new int[splitText.Length];

        for (int i = 0; i < splitText.Length; i++)
        {
            if (int.TryParse(splitText[i], out int score))
            {
                rankingInt[i] = score;
            }
        }

        return rankingInt;
    }
}