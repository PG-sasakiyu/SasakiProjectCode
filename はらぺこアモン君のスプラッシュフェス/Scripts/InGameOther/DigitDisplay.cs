using UnityEngine;

/// <summary>
/// 1桁の数字を表示するクラス（SpriteRenderer版）
/// 0-9の数字スプライトを切り替える
/// </summary>
public class DigitDisplay : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer m_digitRenderer;
    
    [SerializeField]
    private SpriteAnimator m_spriteAnimator;
    
    private int m_currentDigit = -1;
    private Sprite[] m_digitSprites;

    private void Awake()
    {
        if (m_digitRenderer == null)
        {
            m_digitRenderer = GetComponent<SpriteRenderer>();
        }
        
        if (m_spriteAnimator == null)
        {
            m_spriteAnimator = GetComponent<SpriteAnimator>();
        }
    }

    public void Initialize(Sprite[] digitSprites)
    {
        m_digitSprites = digitSprites;
    }

    /// <summary>
    /// 数字を設定（0-9）
    /// </summary>
    public void SetDigit(int digit)
    {
        if (digit < 0 || digit > 9)
        {
            return;
        }

        m_currentDigit = digit;
        
        if (m_digitRenderer != null && m_digitSprites != null && m_digitSprites.Length > digit)
        {
            m_digitRenderer.sprite = m_digitSprites[digit];
        }
    }

    /// <summary>
    /// 数字のアニメーションを再生
    /// </summary>
    public void PlayDigitAnimation(Sprite[] animSprites, bool loop = false)
    {
        if (m_spriteAnimator != null && animSprites != null && animSprites.Length > 0)
        {
            m_spriteAnimator.Play(animSprites, loop);
        }
    }

    /// <summary>
    /// アニメーションを停止
    /// </summary>
    public void StopAnimation()
    {
        if (m_spriteAnimator != null)
        {
            m_spriteAnimator.Stop();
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
}
