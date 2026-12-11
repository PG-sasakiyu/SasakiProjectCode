using UnityEngine;
using TMPro;

/// <summary>
/// カウントダウンタイマーのテキスト表示制御
/// </summary>
public class CountDownTimerView : MonoBehaviour
{
    [SerializeField]
    private InGameTimer m_inGameTimer = null;

    [SerializeField]
    private StageData m_stageData = null;

    [SerializeField]
    private TextMeshProUGUI m_countDownTimerText = null;

    //変更検知用の前回表示した分と秒
    private int m_lastMinutes = -1;
    private int m_lastSeconds = -1;

    //文字列生成用の文字バッファ
    private readonly char[] m_textBuffer = new char[7];

    /// <summary>
    /// テキストバッファの固定文字設定
    /// </summary>
    private void Start()
    {
        m_textBuffer[2] = ' ';
        m_textBuffer[3] = ':';
        m_textBuffer[4] = ' ';
    }

    /// <summary>
    /// 残り時間の算出と表示更新の判定
    /// </summary>
    private void FixedUpdate()
    {
        float remainingTime = Mathf.Max(0f, m_stageData.TimeLimit - m_inGameTimer.ElapsedTime);

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);

        if (minutes != m_lastMinutes || seconds != m_lastSeconds)
        {
            m_lastMinutes = minutes;
            m_lastSeconds = seconds;

            UpdateTimerText(minutes, seconds);
        }
    }

    /// <summary>
    /// 分と秒のバッファ書き込みおよびテキストへの直接反映
    /// </summary>
    private void UpdateTimerText(int minutes, int seconds)
    {
        WriteTwoDigitsToBuffer(minutes, 0);
        WriteTwoDigitsToBuffer(seconds, 5);

        m_countDownTimerText.SetCharArray(m_textBuffer);
    }

    /// <summary>
    /// 二桁の数値を文字に変換してバッファの指定位置へ格納
    /// </summary>
    private void WriteTwoDigitsToBuffer(int value, int startIndex)
    {
        m_textBuffer[startIndex] = (char)('0' + (value / 10));
        m_textBuffer[startIndex + 1] = (char)('0' + (value % 10));
    }
}