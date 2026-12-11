using UnityEngine;
using System.Collections;

/// <summary>
/// Animatorを使用した「Combo」アイコン表示クラス
/// AnimatorControllerにて以下のパラメータを設定してください：
/// - trigger "Show": 表示アニメーション再生
/// - bool "Blink": 点滅アニメーション切り替え
/// - trigger "Hide": 非表示アニメーション再生（オプション）
/// </summary>
public class AnimatedComboIconDisplay : MonoBehaviour
{
    [SerializeField]
    private GameObject m_comboIconObject;

    [SerializeField]
    private Animator m_animator;

    [SerializeField]
    [Tooltip("色を変更する対象のSpriteRenderer（未設定時は自動取得）")]
    private SpriteRenderer m_spriteRenderer;

    [SerializeField]
    [Tooltip("アニメーション後にオブジェクトを非表示にするか")]
    private bool m_hideAfterAnimation = false;

    private bool m_isVisible = false;
    private bool m_isBlinking = false;
    private Color m_baseColor = Color.white;

    private static readonly int s_showTrigger = Animator.StringToHash("Show");
    private static readonly int s_blinkParam = Animator.StringToHash("Blink");
    private static readonly int s_hideTrigger = Animator.StringToHash("Hide");

    private void Awake()
    {
        if (m_comboIconObject == null)
        {
            m_comboIconObject = gameObject;
        }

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

    private void OnEnable()
    {
        ComboScoreDisplay.ComboIconShowEvent += OnComboIconShow;
        ComboScoreDisplay.ComboIconHideEvent += OnComboIconHide;
    }

    private void OnDisable()
    {
        ComboScoreDisplay.ComboIconShowEvent -= OnComboIconShow;
        ComboScoreDisplay.ComboIconHideEvent -= OnComboIconHide;
    }

    private void OnComboIconShow(int comboCount)
    {
        if (comboCount == 1)
        {
            // 1コンボ目：新規表示
            ShowComboIcon();
        }
        else if (comboCount > 1)
        {
            // コンボ継続：点滅中の場合のみ点滅停止
            if (m_isBlinking)
            {
                StopBlinking();
            }
        }
    }

    private void OnComboIconHide()
    {
        HideComboIcon();
    }

    /// <summary>
    /// "COMBO"アイコンを表示してアニメーション再生
    /// </summary>
    public void ShowComboIcon()
    {
        if (m_animator == null || m_comboIconObject == null)
        {
            return;
        }

        // オブジェクトを表示
        m_comboIconObject.SetActive(true);
        m_isVisible = true;

        // 表示アニメーション再生
        m_animator.SetTrigger(s_showTrigger);
    }

    /// <summary>
    /// 点滅アニメーションを開始（外部から呼び出し）
    /// </summary>
    /// <param name="useBlinkSprites">未使用（Animator版では不要）</param>
    public void StartBlinking(bool useBlinkSprites = false)
    {
        if (m_animator == null || m_isBlinking)
        {
            return;
        }

        m_animator.SetBool(s_blinkParam, true);
        m_isBlinking = true;
    }

    /// <summary>
    /// 点滅アニメーションを停止（外部から呼び出し）
    /// </summary>
    public void StopBlinking()
    {
        if (m_animator == null || !m_isBlinking)
        {
            return;
        }

        m_animator.SetBool(s_blinkParam, false);
        m_isBlinking = false;
    }

    /// <summary>
    /// アイコンを非表示にする
    /// </summary>
    public void HideComboIcon()
    {
        if (m_comboIconObject == null)
        {
            return;
        }

        // 非表示アニメーションがあれば再生
        if (m_animator != null && HasParameter(s_hideTrigger))
        {
            m_animator.SetTrigger(s_hideTrigger);
            
            // アニメーション後に非表示
            if (m_hideAfterAnimation)
            {
                StartCoroutine(HideAfterAnimation());
            }
        }
        else
        {
            // アニメーションなしで即座に非表示
            m_comboIconObject.SetActive(false);
            m_isVisible = false;
        }
    }

    /// <summary>
    /// アイコンを回転させる
    /// </summary>
    public IEnumerator RotateIcon(float fromAngle, float toAngle, float duration)
    {
        if (m_comboIconObject == null)
        {
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float currentAngle = Mathf.Lerp(fromAngle, toAngle, t);
            m_comboIconObject.transform.localRotation = Quaternion.Euler(currentAngle, 0f, 0f);
            yield return null;
        }

        m_comboIconObject.transform.localRotation = Quaternion.Euler(toAngle, 0f, 0f);
    }

    /// <summary>
    /// アイコンの回転をリセット
    /// </summary>
    public void ResetRotation()
    {
        if (m_comboIconObject != null)
        {
            m_comboIconObject.transform.localRotation = Quaternion.identity;
        }
    }

    /// <summary>
    /// アイコンの色を変更
    /// </summary>
    public void SetColor(Color color)
    {
        if (m_spriteRenderer != null)
        {
            m_spriteRenderer.color = color;
            m_baseColor = color;
        }
    }

    /// <summary>
    /// 色を徐々に変更
    /// </summary>
    public void SetColorSmooth(Color targetColor, float duration)
    {
        if (m_spriteRenderer != null)
        {
            StartCoroutine(ColorLerpCoroutine(targetColor, duration));
        }
    }

    /// <summary>
    /// 色をリセット
    /// </summary>
    public void ResetColor()
    {
        if (m_spriteRenderer != null)
        {
            m_spriteRenderer.color = m_baseColor;
        }
    }

    private IEnumerator ColorLerpCoroutine(Color targetColor, float duration)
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

    private IEnumerator HideAfterAnimation()
    {
        // アニメーションの長さを取得（簡易版）
        yield return new WaitForSeconds(0.5f);

        m_comboIconObject.SetActive(false);
        m_isVisible = false;
    }

    /// <summary>
    /// Animatorが指定のパラメータを持っているか確認
    /// </summary>
    private bool HasParameter(int parameterHash)
    {
        if (m_animator == null)
        {
            return false;
        }

        foreach (var param in m_animator.parameters)
        {
            if (param.nameHash == parameterHash)
            {
                return true;
            }
        }

        return false;
    }

    public bool IsVisible => m_isVisible;
    public bool IsBlinking => m_isBlinking;
    public Color CurrentColor => m_spriteRenderer != null ? m_spriteRenderer.color : Color.white;
}
