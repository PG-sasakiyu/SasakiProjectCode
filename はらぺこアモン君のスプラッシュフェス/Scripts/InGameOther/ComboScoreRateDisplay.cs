using UnityEngine;
using System.Collections.Generic;

public class ComboScoreRateDisplay : MonoBehaviour
{
    [SerializeField]
    private GameObject m_digitPrefab;

    [SerializeField]
    private Transform m_digitContainer;

    [SerializeField]
    [Tooltip("文字間隔（ワールド単位）")]
    private float m_digitSpacing = 0.3f;

    [SerializeField]
    private ComboUIObjectData m_comboUIData;

    [SerializeField]
    [Tooltip("倍率変更時に自動でアニメーション再生")]
    private bool m_autoPlayAnimation = true;

    private readonly List<DigitDisplay> m_digitDisplays = new List<DigitDisplay>();
    private Sprite[] m_rateDigitSprites;
    private Sprite[] m_timesSignStaticSprites;
    private Sprite[] m_periodStaticSprites;
    private int m_currentRate = -1;
    private bool m_isInitialized = false;

    private enum TokenType
    {
        TimesSign,
        Period,
        Digit
    }

    private struct Token
    {
        public TokenType Type;
        public int Digit;
    }

    private void Awake()
    {
        if (m_digitContainer == null)
        {
            m_digitContainer = transform;
        }

        // Awake時に初期化を試みる
        EnsureInitialized();
    }

    private void EnsureInitialized()
    {
        if (m_isInitialized)
        {
            return;
        }

        BuildStaticSprites();
        m_isInitialized = true;
    }

    public void SetComboUIData(ComboUIObjectData comboUIData)
    {
        m_comboUIData = comboUIData;
        m_isInitialized = false;
        EnsureInitialized();
    }

    public void SetRate(int rate, bool playAnimation = false)
    {
        // 初期化チェック
        EnsureInitialized();

        // ComboUIDataが未設定の場合は警告して終了
        if (m_comboUIData == null)
        {
            Debug.LogWarning("[ComboScoreRateDisplay] ComboUIData is not set. Please assign ComboUIObjectData in Inspector.");
            return;
        }

        rate = Mathf.Max(0, rate);
        m_currentRate = rate;

        var tokens = BuildTokens(rate);
        EnsureDigitCount(tokens.Count);

        bool shouldPlay = playAnimation || m_autoPlayAnimation;

        for (int i = 0; i < tokens.Count; i++)
        {
            // DigitDisplayがnullでないことを確認
            if (m_digitDisplays[i] == null)
            {
                Debug.LogError($"[ComboScoreRateDisplay] DigitDisplay at index {i} is null!");
                continue;
            }

            ApplyToken(m_digitDisplays[i], tokens[i], shouldPlay, false);
            m_digitDisplays[i].SetActive(true);
        }

        for (int i = tokens.Count; i < m_digitDisplays.Count; i++)
        {
            if (m_digitDisplays[i] != null)
            {
                m_digitDisplays[i].SetActive(false);
            }
        }

        UpdateDigitPositions(tokens.Count);
    }

    public void PlayBlinkAnimation(int rate, bool loop = true)
    {
        // 初期化チェック
        EnsureInitialized();

        // ComboUIDataが未設定の場合は警告して終了
        if (m_comboUIData == null)
        {
            Debug.LogWarning("[ComboScoreRateDisplay] ComboUIData is not set. Cannot play blink animation.");
            return;
        }

        rate = Mathf.Max(0, rate);
        m_currentRate = rate;

        var tokens = BuildTokens(rate);
        EnsureDigitCount(tokens.Count);

        for (int i = 0; i < tokens.Count; i++)
        {
            if (m_digitDisplays[i] == null)
            {
                Debug.LogError($"[ComboScoreRateDisplay] DigitDisplay at index {i} is null!");
                continue;
            }

            ApplyToken(m_digitDisplays[i], tokens[i], true, true, loop);
            m_digitDisplays[i].SetActive(true);
        }

        for (int i = tokens.Count; i < m_digitDisplays.Count; i++)
        {
            if (m_digitDisplays[i] != null)
            {
                m_digitDisplays[i].SetActive(false);
            }
        }

        UpdateDigitPositions(tokens.Count);
    }

    public void StopAnimation()
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit != null)
            {
                digit.StopAnimation();
            }
        }
    }

    public void Clear()
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit != null)
            {
                digit.SetActive(false);
            }
        }
    }

    public void ResetRotation()
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit != null && digit.gameObject.activeSelf)
            {
                digit.transform.localRotation = Quaternion.identity;
            }
        }
    }

    public int CurrentRate => m_currentRate;

    private void BuildStaticSprites()
    {
        m_rateDigitSprites = BuildDigitSprites(m_comboUIData != null ? m_comboUIData.RateNumSprites : null);
        m_timesSignStaticSprites = BuildSingleSpriteArray(m_comboUIData != null ? m_comboUIData.TimessignSprites : null);
        m_periodStaticSprites = BuildSingleSpriteArray(m_comboUIData != null ? m_comboUIData.PeriodSprites : null);
    }

    private static Sprite[] BuildDigitSprites(List<ComboUIObjectData.SpriteArray> source)
    {
        if (source == null || source.Count == 0)
        {
            return null;
        }

        var sprites = new Sprite[source.Count];
        for (int i = 0; i < source.Count; i++)
        {
            var items = source[i] != null ? source[i].items : null;
            sprites[i] = items != null && items.Length > 0 ? items[0] : null;
        }

        return sprites;
    }

    private static Sprite[] BuildSingleSpriteArray(Sprite[] source)
    {
        if (source == null || source.Length == 0)
        {
            return null;
        }

        return new[] { source[0] };
    }

    private List<Token> BuildTokens(int rate)
    {
        var tokens = new List<Token>();
        tokens.Add(new Token { Type = TokenType.TimesSign });

        string rateText = rate.ToString();
        for (int i = 0; i < rateText.Length; i++)
        {
            char character = rateText[i];
            if (character >= '0' && character <= '9')
            {
                tokens.Add(new Token { Type = TokenType.Digit, Digit = character - '0' });
            }
        }

        return tokens;
    }

    private void ApplyToken(DigitDisplay display, Token token, bool playAnimation, bool isBlink, bool loop = false)
    {
        if (display == null)
        {
            Debug.LogError("[ComboScoreRateDisplay] ApplyToken: display is null!");
            return;
        }

        switch (token.Type)
        {
            case TokenType.TimesSign:
                InitializeDisplay(display, m_timesSignStaticSprites);
                if (!PlayTokenAnimation(display, isBlink ? m_comboUIData?.TimessignBlinkSprites : m_comboUIData?.TimessignSprites, playAnimation, loop))
                {
                    // スプライトがない場合は何もしない（エラーではない）
                    if (m_timesSignStaticSprites != null && m_timesSignStaticSprites.Length > 0)
                    {
                        display.SetDigit(0);
                    }
                }
                break;
            case TokenType.Period:
                InitializeDisplay(display, m_periodStaticSprites);
                if (!PlayTokenAnimation(display, isBlink ? m_comboUIData?.PeriodBlinkSprites : m_comboUIData?.PeriodSprites, playAnimation, loop))
                {
                    if (m_periodStaticSprites != null && m_periodStaticSprites.Length > 0)
                    {
                        display.SetDigit(0);
                    }
                }
                break;
            case TokenType.Digit:
                InitializeDisplay(display, m_rateDigitSprites);
                if (playAnimation)
                {
                    if (!PlayRateDigitAnimation(display, token.Digit, isBlink, loop))
                    {
                        // アニメーションスプライトがない場合は静的スプライトを表示
                        if (m_rateDigitSprites != null && token.Digit < m_rateDigitSprites.Length)
                        {
                            display.SetDigit(token.Digit);
                        }
                    }
                }
                else
                {
                    if (m_rateDigitSprites != null && token.Digit < m_rateDigitSprites.Length)
                    {
                        display.SetDigit(token.Digit);
                    }
                }
                break;
        }
    }

    private void InitializeDisplay(DigitDisplay display, Sprite[] sprites)
    {
        if (display == null)
        {
            Debug.LogError("[ComboScoreRateDisplay] InitializeDisplay: display is null!");
            return;
        }

        if (sprites != null && sprites.Length > 0)
        {
            display.Initialize(sprites);
        }
        else
        {
            // スプライトがない場合はダミースプライト配列で初期化
            // これにより SetDigit() でのNullReferenceExceptionを防ぐ
            display.Initialize(new Sprite[10]);
        }
    }

    private bool PlayTokenAnimation(DigitDisplay display, Sprite[] sprites, bool playAnimation, bool loop)
    {
        if (!playAnimation || sprites == null || sprites.Length == 0)
        {
            return false;
        }

        if (display == null)
        {
            return false;
        }

        display.PlayDigitAnimation(sprites, loop);
        return true;
    }

    private bool PlayRateDigitAnimation(DigitDisplay display, int digit, bool isBlink, bool loop)
    {
        if (m_comboUIData == null || display == null)
        {
            return false;
        }

        var sources = isBlink ? m_comboUIData.RateNumBlinkSprites : m_comboUIData.RateNumSprites;
        if (sources == null || digit < 0 || digit >= sources.Count)
        {
            return false;
        }

        var sprites = sources[digit] != null ? sources[digit].items : null;
        if (sprites != null && sprites.Length > 0)
        {
            display.PlayDigitAnimation(sprites, loop);
            return true;
        }

        return false;
    }

    private void EnsureDigitCount(int count)
    {
        while (m_digitDisplays.Count < count)
        {
            CreateDigitDisplay();
        }
    }

    private void CreateDigitDisplay()
    {
        GameObject digitObj;
        if (m_digitPrefab != null)
        {
            digitObj = Instantiate(m_digitPrefab, m_digitContainer);
        }
        else
        {
            digitObj = new GameObject($"RateDigit_{m_digitDisplays.Count}");
            digitObj.transform.SetParent(m_digitContainer);
            digitObj.AddComponent<SpriteRenderer>();
            digitObj.AddComponent<SpriteAnimator>();
            digitObj.AddComponent<DigitDisplay>();
            Debug.LogWarning("[ComboScoreRateDisplay] Digit prefab not set. Creating default digit display.");
        }

        DigitDisplay digitDisplay = digitObj.GetComponent<DigitDisplay>();
        
        if (digitDisplay == null)
        {
            Debug.LogError("[ComboScoreRateDisplay] Failed to get DigitDisplay component from prefab!");
            Destroy(digitObj);
            // 空の要素を追加して配列のインデックスを維持
            m_digitDisplays.Add(null);
            return;
        }

        // 初期化（スプライトがあれば）
        if (m_rateDigitSprites != null && m_rateDigitSprites.Length > 0)
        {
            digitDisplay.Initialize(m_rateDigitSprites);
        }
        else
        {
            // ダミー初期化でNullReferenceExceptionを防ぐ
            digitDisplay.Initialize(new Sprite[10]);
        }

        m_digitDisplays.Add(digitDisplay);
    }

    private void UpdateDigitPositions(int activeCount)
    {
        if (activeCount <= 0)
        {
            return;
        }

        float totalWidth = (activeCount - 1) * m_digitSpacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < activeCount && i < m_digitDisplays.Count; i++)
        {
            if (m_digitDisplays[i] == null)
            {
                continue;
            }

            Transform digitTransform = m_digitDisplays[i].transform;
            if (digitTransform != null)
            {
                float xPos = startX + i * m_digitSpacing;
                Vector3 localPos = digitTransform.localPosition;
                localPos.x = xPos;
                digitTransform.localPosition = localPos;
            }
        }
    }
}
