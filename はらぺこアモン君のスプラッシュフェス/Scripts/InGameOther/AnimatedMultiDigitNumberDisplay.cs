using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Animatorを使用した複数桁の数字表示クラス（ワールド空間用）
/// 各桁に AnimatedDigitDisplay を使用
/// </summary>
public class AnimatedMultiDigitNumberDisplay : MonoBehaviour
{
    [SerializeField]
    [Tooltip("AnimatedDigitDisplayコンポーネントを持つプレハブ")]
    private GameObject m_digitPrefab;

    [SerializeField]
    private Transform m_digitContainer;

    [SerializeField]
    [Tooltip("桁間隔（ワールド単位）")]
    private float m_digitSpacing = 0.3f;

    [SerializeField]
    [Tooltip("右から左に配置（false: 左から右）")]
    private bool m_rightToLeft = true;

    [SerializeField]
    [Tooltip("数字変更時に自動でアニメーション再生")]
    private bool m_autoPlayAnimation = true;

    private List<AnimatedDigitDisplay> m_digitDisplays = new List<AnimatedDigitDisplay>();
    private int m_currentNumber = -1;
    private bool m_isBlinking = false;

    private void Awake()
    {
        if (m_digitContainer == null)
        {
            m_digitContainer = transform;
        }
    }

    /// <summary>
    /// 数字を表示
    /// </summary>
    /// <param name="number">表示する数字</param>
    /// <param name="playAnimation">アニメーション再生</param>
    public void SetNumber(int number, bool playAnimation = false)
    {
        if (number < 0)
        {
            number = 0;
        }

        m_currentNumber = number;

        string numberStr = number.ToString();
        int digitCount = numberStr.Length;

        EnsureDigitCount(digitCount);

        for (int i = 0; i < digitCount; i++)
        {
            int digit = int.Parse(numberStr[i].ToString());

            if (playAnimation || m_autoPlayAnimation)
            {
                m_digitDisplays[i].SetDigit(digit, true);
            }
            else
            {
                m_digitDisplays[i].SetDigit(digit, false);
            }

            m_digitDisplays[i].SetActive(true);
        }

        for (int i = digitCount; i < m_digitDisplays.Count; i++)
        {
            m_digitDisplays[i].SetActive(false);
        }

        UpdateDigitPositions(digitCount);
    }

    /// <summary>
    /// 点滅アニメーションを開始
    /// </summary>
    public void StartBlink(int number)
    {
        SetNumber(number, false);
        m_isBlinking = true;

        foreach (var digit in m_digitDisplays)
        {
            if (digit.gameObject.activeSelf)
            {
                digit.SetBlink(true);
            }
        }
    }

    /// <summary>
    /// 点滅アニメーションを停止
    /// </summary>
    public void StopBlink()
    {
        m_isBlinking = false;

        foreach (var digit in m_digitDisplays)
        {
            digit.SetBlink(false);
        }
    }

    /// <summary>
    /// 全桁のアニメーション再生
    /// </summary>
    public void PlayAllDigitsAnimation()
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit.gameObject.activeSelf)
            {
                digit.PlayAnimation();
            }
        }
    }

    /// <summary>
    /// 表示をクリア
    /// </summary>
    public void Clear()
    {
        foreach (var digit in m_digitDisplays)
        {
            digit.SetActive(false);
        }

        m_currentNumber = -1;
    }

    /// <summary>
    /// 全桁の色を変更
    /// </summary>
    /// <param name="color">設定する色</param>
    public void SetColor(Color color)
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit.gameObject.activeSelf)
            {
                digit.SetColor(color);
            }
        }
    }

    /// <summary>
    /// 全桁の色を徐々に変更
    /// </summary>
    /// <param name="targetColor">目標の色</param>
    /// <param name="duration">変更にかける時間（秒）</param>
    public void SetColorSmooth(Color targetColor, float duration)
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit.gameObject.activeSelf)
            {
                digit.SetColorSmooth(targetColor, duration);
            }
        }
    }

    /// <summary>
    /// 全桁の色をリセット
    /// </summary>
    public void ResetColor()
    {
        foreach (var digit in m_digitDisplays)
        {
            digit.ResetColor();
        }
    }

    /// <summary>
    /// 回転をリセット
    /// </summary>
    public void ResetRotation()
    {
        transform.localRotation = Quaternion.identity;
    }

    /// <summary>
    /// 必要な桁数のDigitDisplayを確保
    /// </summary>
    private void EnsureDigitCount(int count)
    {
        while (m_digitDisplays.Count < count)
        {
            CreateDigitDisplay();
        }
    }

    /// <summary>
    /// AnimatedDigitDisplayを生成
    /// </summary>
    private void CreateDigitDisplay()
    {
        GameObject digitObj = null;

        if (m_digitPrefab != null)
        {
            digitObj = Instantiate(m_digitPrefab, m_digitContainer);
        }
        else
        {
            digitObj = new GameObject($"Digit_{m_digitDisplays.Count}");
            digitObj.transform.SetParent(m_digitContainer);
            digitObj.AddComponent<AnimatedDigitDisplay>();
            Debug.LogWarning("AnimatedMultiDigitNumberDisplay: Digit prefab not assigned. Creating default.");
        }

        var digitDisplay = digitObj.GetComponent<AnimatedDigitDisplay>();
        if (digitDisplay == null)
        {
            Debug.LogError("AnimatedMultiDigitNumberDisplay: Digit prefab must have AnimatedDigitDisplay component.");
            Destroy(digitObj);
            return;
        }

        digitDisplay.SetActive(false);
        m_digitDisplays.Add(digitDisplay);

        UpdateDigitPositions(m_digitDisplays.Count);
    }

    /// <summary>
    /// 桁の位置を更新
    /// </summary>
    private void UpdateDigitPositions(int activeDigitCount)
    {
        float totalWidth = (activeDigitCount - 1) * m_digitSpacing;
        float startX = m_rightToLeft ? totalWidth / 2f : -totalWidth / 2f;

        for (int i = 0; i < activeDigitCount && i < m_digitDisplays.Count; i++)
        {
            float offset = m_rightToLeft ? -i * m_digitSpacing : i * m_digitSpacing;
            m_digitDisplays[i].transform.localPosition = new Vector3(startX + offset, 0f, 0f);
        }
    }

    public int CurrentNumber => m_currentNumber;
    public bool IsBlinking => m_isBlinking;
}
