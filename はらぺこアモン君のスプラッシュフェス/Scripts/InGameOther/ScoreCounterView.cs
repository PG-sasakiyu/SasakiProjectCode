using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// スコアのUI表示および桁数・カンマの制御
/// </summary>
public class CoinCounterView : MonoBehaviour
{
    [SerializeField]
    private Image[] m_numberSprites = new Image[MaxDigit];

    [SerializeField]
    private Image[] m_commaSprites = new Image[2];

    [SerializeField]
    private ScoreUIData m_scoreUIData = null;

    [SerializeField]
    private bool m_updateScore = false;

    private const int MaxDigit = 7;

    private int targetScore;

    //変更検知用キャッシュ
    private int m_lastScore = -1;

    /// <summary>
    /// 自動更新有効時のスコア監視とUI反映
    /// </summary>
    private void FixedUpdate()
    {
        if (!m_updateScore)
        {
            return;
        }

        int currentTotal = CoinCounter.Instance.TotalScore;

        if (currentTotal != m_lastScore)
        {
            m_lastScore = currentTotal;
            TransToUI(currentTotal);
        }
    }

    /// <summary>
    /// 外部からの更新用スコア設定
    /// </summary>
    public void UpdateScore(int newScore)
    {
        targetScore = newScore;
    }

    /// <summary>
    /// 設定されたスコアの手動UI更新
    /// </summary>
    public void UpdateText()
    {
        TransToUI(targetScore);
    }

    /// <summary>
    /// スコア数値の各桁への分割とUI画像への適用
    /// </summary>
    public void TransToUI(int score)
    {
        int tempScore = score;
        int activeDigitCount = (score == 0) ? 1 : 0;

        //有効な桁数の算出
        int tempForDigit = score;
        while (tempForDigit > 0 && activeDigitCount < MaxDigit)
        {
            activeDigitCount++;
            tempForDigit /= 10;
        }

        Sprite[] sprites = m_scoreUIData.SpritesInfo.ScoreSprite;

        for (int i = 0; i < MaxDigit; i++)
        {
            if (i < activeDigitCount)
            {
                int currentDigit = tempScore % 10;
                tempScore /= 10;

                m_numberSprites[i].enabled = true;
                m_numberSprites[i].sprite = sprites[currentDigit];
            }
            else
            {
                m_numberSprites[i].enabled = false;
            }
        }

        UpdateCommaDisplay(activeDigitCount);
    }

    /// <summary>
    /// 表示桁数に基づくカンマの表示切り替え
    /// </summary>
    private void UpdateCommaDisplay(int activeDigitCount)
    {
        m_commaSprites[0].enabled = (activeDigitCount >= 4);
        m_commaSprites[1].enabled = (activeDigitCount >= 7);
    }
}