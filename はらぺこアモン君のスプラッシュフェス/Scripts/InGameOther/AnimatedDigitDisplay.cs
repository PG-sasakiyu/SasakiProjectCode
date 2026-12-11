using UnityEngine;

/// <summary>
/// Animator制御による1桁の数字表示クラス
/// MultiDigitNumberDisplay の代わりに AnimatedMultiDigitNumberDisplay から使用される
/// 
/// ?? 【未テスト】AnimatorController が設定されていない場合の挙動は未確認
/// TODO: DigitAnimatorController.controller を作成してテストすること
///       詳細は README_AnimatorSetup.md を参照
/// 
/// 必要なAnimatorパラメータ:
/// - int "Digit" (0-9)
/// - bool "Blink"
/// - trigger "Play"
/// </summary>
public class AnimatedDigitDisplay : MonoBehaviour
{
    [SerializeField]
    private Animator m_animator;

    [SerializeField]
    [Tooltip("数字が変わった時に自動でPlayトリガーを発火")]
    private bool m_autoTriggerOnChange = true;

    [SerializeField]
    [Tooltip("色を変更する対象のSpriteRenderer（未設定時は自動取得）")]
    private SpriteRenderer m_spriteRenderer;

    private int m_currentDigit = -1;
    private bool m_isBlinking = false;
    private Color m_baseColor = Color.white;

    private static readonly int s_digitParam = Animator.StringToHash("Digit");
    private static readonly int s_blinkParam = Animator.StringToHash("Blink");
    private static readonly int s_playTrigger = Animator.StringToHash("Play");

    private void Awake()
    {
        if (m_animator == null)
        {
            m_animator = GetComponent<Animator>();
        }

        if (m_spriteRenderer == null)
        {
            m_spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (m_spriteRenderer != null)
        {
            m_baseColor = m_spriteRenderer.color;
        }
    }

    /// <summary>
    /// 数字を設定（0-9）
    /// </summary>
    /// <param name="digit">表示する数字</param>
    /// <param name="playAnimation">アニメーション再生トリガーを発火するか</param>
    public void SetDigit(int digit, bool playAnimation = false)
    {
        if (digit < 0 || digit > 9)
        {
            Debug.LogWarning($"AnimatedDigitDisplay: Invalid digit value {digit}. Must be 0-9.");
            return;
        }

        if (m_animator == null)
        {
            return;
        }

        bool digitChanged = m_currentDigit != digit;
        m_currentDigit = digit;

        m_animator.SetInteger(s_digitParam, digit);

        if (playAnimation || (m_autoTriggerOnChange && digitChanged))
        {
            m_animator.SetTrigger(s_playTrigger);
        }
    }

    /// <summary>
    /// 点滅状態を設定
    /// </summary>
    public void SetBlink(bool blink)
    {
        if (m_animator == null)
        {
            return;
        }

        m_isBlinking = blink;
        m_animator.SetBool(s_blinkParam, blink);
    }

    /// <summary>
    /// 数字の色を変更
    /// </summary>
    /// <param name="color">設定する色</param>
    public void SetColor(Color color)
    {
        if (m_spriteRenderer != null)
        {
            m_spriteRenderer.color = color;
            m_baseColor = color;
        }
    }

    /// <summary>
    /// 色をリセット（初期色に戻す）
/// </summary>
    public void ResetColor()
    {
        if (m_spriteRenderer != null)
        {
            m_spriteRenderer.color = m_baseColor;
        }
    }

    /// <summary>
    /// 色を徐々に変更（Lerp）
    /// </summary>
    /// <param name="targetColor">目標の色</param>
    /// <param name="duration">変更にかける時間（秒）</param>
    public void SetColorSmooth(Color targetColor, float duration)
    {
        if (m_spriteRenderer != null)
        {
            StartCoroutine(ColorLerpCoroutine(targetColor, duration));
        }
    }

    private System.Collections.IEnumerator ColorLerpCoroutine(Color targetColor, float duration)
    {
        Color startColor = m_spriteRenderer.color;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            m_spriteRenderer.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }

        m_spriteRenderer.color = targetColor;
        m_baseColor = targetColor;
    }

    /// <summary>
    /// アニメーション再生トリガーを発火
    /// </summary>
    public void PlayAnimation()
    {
        if (m_animator != null)
        {
            m_animator.SetTrigger(s_playTrigger);
        }
    }

    /// <summary>
    /// Animatorをリセット（初期状態に戻す）
    /// </summary>
    public void ResetAnimator()
    {
        if (m_animator != null)
        {
            m_animator.SetInteger(s_digitParam, 0);
            m_animator.SetBool(s_blinkParam, false);
            m_animator.Rebind();
        }
    }

    /// <summary>
    /// 表示/非表示を切り替え
    /// </summary>
    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
    }

    public int CurrentDigit => m_currentDigit;
    public bool IsBlinking => m_isBlinking;
    public Color CurrentColor => m_spriteRenderer != null ? m_spriteRenderer.color : Color.white;
}
