using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Animator版の倍率表示クラス
/// ComboScoreRateDisplay の Animator 対応版
/// AnimationClip で倍率の数字と記号を管理
/// 
/// ?? 【未テスト】AnimatorController が設定されていない場合の挙動は未確認
/// TODO: RateDigitAnimatorController と TimesSignAnimatorController を作成
///       詳細は README_AnimatedRateDisplaySetup.md を参照
/// 
/// ?? 【オプション】この機能は完全にオプションです
/// NOTE: 旧版の ComboScoreRateDisplay でも動作します
///       時間がない場合は、この機能の実装は後回しでOK
/// </summary>
public class AnimatedComboScoreRateDisplay : MonoBehaviour
{
    [Header("Display Components")]
    [SerializeField]
    [Tooltip("倍率数字表示用のプレハブ（AnimatedDigitDisplay を含む）")]
    private GameObject m_digitPrefab;

    [SerializeField]
    [Tooltip("× 記号表示用のオブジェクト")]
    private GameObject m_timesSignObject;

    [SerializeField]
    [Tooltip("× 記号の Animator")]
    private Animator m_timesSignAnimator;

    [SerializeField]
    private Transform m_digitContainer;

    [Header("Layout Settings")]
    [SerializeField]
    [Tooltip("文字間隔（ワールド単位）")]
    private float m_digitSpacing = 0.3f;

    [SerializeField]
    [Tooltip("× 記号のオフセット")]
    private float m_timesSignOffset = -0.5f;

    [Header("Animation Settings")]
    [SerializeField]
    [Tooltip("倍率変更時に自動でアニメーション再生")]
    private bool m_autoPlayAnimation = true;

    private readonly List<AnimatedDigitDisplay> m_digitDisplays = new List<AnimatedDigitDisplay>();
    private int m_currentRate = -1;
    private bool m_isBlinking = false;

    private static readonly int s_showTrigger = Animator.StringToHash("Show");
    private static readonly int s_blinkParam = Animator.StringToHash("Blink");

    private void Awake()
    {
        if (m_digitContainer == null)
        {
            m_digitContainer = transform;
        }

        if (m_timesSignAnimator == null && m_timesSignObject != null)
        {
            m_timesSignAnimator = m_timesSignObject.GetComponent<Animator>();
        }
    }

    /// <summary>
    /// 倍率を設定
    /// </summary>
    /// <param name="rate">倍率（例: 2, 3, 10）</param>
    /// <param name="playAnimation">アニメーション再生</param>
    public void SetRate(int rate, bool playAnimation = false)
    {
        rate = Mathf.Max(0, rate);
        m_currentRate = rate;

        // × 記号を表示
        ShowTimesSign(playAnimation);

        // 数字を表示
        string rateText = rate.ToString();
        int digitCount = rateText.Length;

        EnsureDigitCount(digitCount);

        bool shouldPlay = playAnimation || m_autoPlayAnimation;

        for (int i = 0; i < digitCount; i++)
        {
            int digit = int.Parse(rateText[i].ToString());
            
            if (m_digitDisplays[i] != null)
            {
                m_digitDisplays[i].SetDigit(digit, shouldPlay);
                m_digitDisplays[i].SetActive(true);
            }
        }

        // 未使用の桁を非表示
        for (int i = digitCount; i < m_digitDisplays.Count; i++)
        {
            if (m_digitDisplays[i] != null)
            {
                m_digitDisplays[i].SetActive(false);
            }
        }

        UpdateDigitPositions(digitCount);
    }

    /// <summary>
    /// 点滅アニメーションを開始
    /// </summary>
    /// <param name="rate">倍率</param>
    /// <param name="loop">ループ再生</param>
    public void PlayBlinkAnimation(int rate, bool loop = true)
    {
        rate = Mathf.Max(0, rate);
        m_currentRate = rate;

        // × 記号の点滅
        if (m_timesSignAnimator != null)
        {
            m_timesSignAnimator.SetBool(s_blinkParam, true);
        }

        // 数字の点滅
        string rateText = rate.ToString();
        int digitCount = rateText.Length;

        EnsureDigitCount(digitCount);

        for (int i = 0; i < digitCount; i++)
        {
            int digit = int.Parse(rateText[i].ToString());
            
            if (m_digitDisplays[i] != null)
            {
                m_digitDisplays[i].SetDigit(digit, false);
                m_digitDisplays[i].SetBlink(true);
                m_digitDisplays[i].SetActive(true);
            }
        }

        // 未使用の桁を非表示
        for (int i = digitCount; i < m_digitDisplays.Count; i++)
        {
            if (m_digitDisplays[i] != null)
            {
                m_digitDisplays[i].SetActive(false);
            }
        }

        UpdateDigitPositions(digitCount);
        m_isBlinking = true;
    }

    /// <summary>
    /// アニメーション停止
    /// </summary>
    public void StopAnimation()
    {
        // × 記号の点滅停止
        if (m_timesSignAnimator != null)
        {
            m_timesSignAnimator.SetBool(s_blinkParam, false);
        }

        // 数字の点滅停止
        foreach (var digit in m_digitDisplays)
        {
            if (digit != null)
            {
                digit.SetBlink(false);
            }
        }

        m_isBlinking = false;
    }

    /// <summary>
    /// 表示をクリア
    /// </summary>
    public void Clear()
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit != null)
            {
                digit.SetActive(false);
            }
        }

        if (m_timesSignObject != null)
        {
            m_timesSignObject.SetActive(false);
        }

        m_currentRate = -1;
    }

    /// <summary>
    /// 回転をリセット
    /// </summary>
    public void ResetRotation()
    {
        transform.localRotation = Quaternion.identity;

        foreach (var digit in m_digitDisplays)
        {
            if (digit != null && digit.gameObject.activeSelf)
            {
                digit.transform.localRotation = Quaternion.identity;
            }
        }

        if (m_timesSignObject != null)
        {
            m_timesSignObject.transform.localRotation = Quaternion.identity;
        }
    }

    /// <summary>
    /// × 記号を表示
    /// </summary>
    private void ShowTimesSign(bool playAnimation)
    {
        if (m_timesSignObject == null)
        {
            return;
        }

        m_timesSignObject.SetActive(true);

        if (playAnimation && m_timesSignAnimator != null)
        {
            m_timesSignAnimator.SetTrigger(s_showTrigger);
        }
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
            digitObj = new GameObject($"RateDigit_{m_digitDisplays.Count}");
            digitObj.transform.SetParent(m_digitContainer);
            digitObj.AddComponent<AnimatedDigitDisplay>();
            Debug.LogWarning("[AnimatedComboScoreRateDisplay] Digit prefab not set. Creating default.");
        }

        var digitDisplay = digitObj.GetComponent<AnimatedDigitDisplay>();
        if (digitDisplay == null)
        {
            Debug.LogError("[AnimatedComboScoreRateDisplay] Digit prefab must have AnimatedDigitDisplay component.");
            Destroy(digitObj);
            m_digitDisplays.Add(null);
            return;
        }

        digitDisplay.SetActive(false);
        m_digitDisplays.Add(digitDisplay);
    }

    /// <summary>
    /// 桁の位置を更新
    /// </summary>
    private void UpdateDigitPositions(int activeDigitCount)
    {
        if (activeDigitCount <= 0)
        {
            return;
        }

        // × 記号を配置
        if (m_timesSignObject != null)
        {
            m_timesSignObject.transform.localPosition = new Vector3(m_timesSignOffset, 0f, 0f);
        }

        // 数字を × 記号の右側に配置
        float startX = m_timesSignOffset + m_digitSpacing;

        for (int i = 0; i < activeDigitCount && i < m_digitDisplays.Count; i++)
        {
            if (m_digitDisplays[i] == null)
            {
                continue;
            }

            float xPos = startX + i * m_digitSpacing;
            m_digitDisplays[i].transform.localPosition = new Vector3(xPos, 0f, 0f);
        }
    }

    public int CurrentRate => m_currentRate;
    public bool IsBlinking => m_isBlinking;
}
