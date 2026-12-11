using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// カウントダウンタイマーのUI表示制御
/// </summary>
public class CountDownTimerUI : MonoBehaviour
{
    [SerializeField]
    private InGameTimer m_inGameTimer = null;

    [SerializeField]
    private StageData m_stageData = null;

    [SerializeField]
    private TimerUIData m_timerUIData = null;

    [SerializeField]
    private Image[] m_image = new Image[3];

    [SerializeField]
    private RectTransform[] m_transform = new RectTransform[3];

    // ステージの制限時間
    private float m_timer = 0;

    // 変更検知用の前回表示した秒数
    private int m_lastDisplayedTime = -1;

    /// <summary>
    /// 制限時間の初期設定
    /// </summary>
    private void Start()
    {
        m_timer = m_stageData.TimeLimit;
    }

    /// <summary>
    /// 残り時間の算出と変更検知によるUI更新
    /// </summary>
    private void FixedUpdate()
    {
        int currentTime = Mathf.Max(0, (int)(m_timer - m_inGameTimer.ElapsedTime));

        if (currentTime != m_lastDisplayedTime)
        {
            m_lastDisplayedTime = currentTime;
            TransToUI(currentTime);
        }
    }

    /// <summary>
    /// 残り時間に応じたスプライトと配置の更新
    /// </summary>
    private void TransToUI(int time)
    {
        int digit = UpdateTimerSprites(time);
        SetPos(digit);
    }

    /// <summary>
    /// 各桁の数値算出とスプライトの反映および表示桁数の取得
    /// </summary>
    private int UpdateTimerSprites(int time)
    {
        int digit = 3;

        int three = time / 100;
        int two = (time % 100) / 10;
        int one = time % 10;

        Sprite[] timerSprites = m_timerUIData.SpritesInfo.TimerSprite;

        if (three != 0)
        {
            m_image[2].sprite = timerSprites[three];
        }
        else
        {
            digit--;
        }

        if (three + two != 0)
        {
            m_image[1].sprite = timerSprites[two];
        }
        else
        {
            digit--;
        }

        if (one >= 0)
        {
            m_image[0].sprite = timerSprites[one];
        }

        return digit;
    }

    /// <summary>
    /// 表示桁数に応じた座標配列の選択とUIへの適用
    /// </summary>
    private void SetPos(int digit)
    {
        switch (digit)
        {
            case 3:
                ApplyLayout(m_timerUIData.TimersInfo.ThreePosX, 3);
                break;
            case 2:
                ApplyLayout(m_timerUIData.TimersInfo.TowPosX, 2);
                break;
            case 1:
                ApplyLayout(m_timerUIData.TimersInfo.OnePosX, 1);
                break;
        }
    }

    /// <summary>
    /// 指定桁数に応じた画像の表示切り替えと座標の一括適用
    /// </summary>
    private void ApplyLayout(float[] posXArray, int activeDigitCount)
    {
        for (int i = 0; i < m_image.Length; i++)
        {
            bool isActive = i < activeDigitCount;
            m_image[i].enabled = isActive;

            if (isActive)
            {
                m_transform[i].anchoredPosition = new Vector2(posXArray[i], 0.0f);
            }
        }
    }
}