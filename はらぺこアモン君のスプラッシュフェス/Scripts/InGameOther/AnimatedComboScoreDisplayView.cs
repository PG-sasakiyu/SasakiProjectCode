using UnityEngine;
using System.Collections;

/// <summary>
/// AnimatedMultiDigitNumberDisplay に対応した ComboScoreDisplayView
/// 既存の MultiDigitNumberDisplay の代わりに AnimatedMultiDigitNumberDisplay を使用
/// ComboScoreRateDisplay と AnimatedComboScoreRateDisplay の両方に対応
/// </summary>
internal sealed class AnimatedComboScoreDisplayView
{
    private readonly AnimatedMultiDigitNumberDisplay m_comboDisplay;
    private readonly AnimatedMultiDigitNumberDisplay m_scoreDisplay;
    private readonly object m_comboIconAnimator;  // ComboIconAnimator or AnimatedComboIconDisplay
    private readonly ComboScoreRateDisplay m_spriteRateDisplay;
    private readonly AnimatedComboScoreRateDisplay m_animatedRateDisplay;
    private bool m_isComboBlinking;

    // 旧版（Sprite版）のコンストラクタ - 互換性のため残す
    public AnimatedComboScoreDisplayView(
        AnimatedMultiDigitNumberDisplay comboDisplay, 
        AnimatedMultiDigitNumberDisplay scoreDisplay, 
        ComboIconAnimator comboIconAnimator, 
        ComboScoreRateDisplay rateDisplay)
    {
        m_comboDisplay = comboDisplay;
        m_scoreDisplay = scoreDisplay;
        m_comboIconAnimator = comboIconAnimator;
        m_spriteRateDisplay = rateDisplay;
        m_animatedRateDisplay = null;
    }

    // Animator版のComboIconに対応したコンストラクタ（旧RateDisplay）
    public AnimatedComboScoreDisplayView(
        AnimatedMultiDigitNumberDisplay comboDisplay, 
        AnimatedMultiDigitNumberDisplay scoreDisplay, 
        AnimatedComboIconDisplay comboIconAnimator, 
        ComboScoreRateDisplay rateDisplay)
    {
        m_comboDisplay = comboDisplay;
        m_scoreDisplay = scoreDisplay;
        m_comboIconAnimator = comboIconAnimator;
        m_spriteRateDisplay = rateDisplay;
        m_animatedRateDisplay = null;
    }

    // 完全Animator版のコンストラクタ（新RateDisplay）
    public AnimatedComboScoreDisplayView(
        AnimatedMultiDigitNumberDisplay comboDisplay, 
        AnimatedMultiDigitNumberDisplay scoreDisplay, 
        AnimatedComboIconDisplay comboIconAnimator, 
        AnimatedComboScoreRateDisplay rateDisplay)
    {
        m_comboDisplay = comboDisplay;
        m_scoreDisplay = scoreDisplay;
        m_comboIconAnimator = comboIconAnimator;
        m_spriteRateDisplay = null;
        m_animatedRateDisplay = rateDisplay;
    }

    public bool HasComboDisplay => m_comboDisplay != null;

    public bool HasScoreDisplay => m_scoreDisplay != null;

    public bool HasRateDisplay => m_spriteRateDisplay != null || m_animatedRateDisplay != null;

    public bool IsComboBlinking => m_isComboBlinking;

    /// <summary>
    /// ComboUIObjectData の適用は不要（Animator使用のため）
    /// Sprite版のRateDisplayを使用している場合のみ適用
    /// </summary>
    public void ApplyComboUIData(ComboUIObjectData comboUIData)
    {
        // Animator使用時はスプライト配列設定が不要
        // レート表示がSprite版の場合のみ設定
        if (m_spriteRateDisplay != null)
        {
            m_spriteRateDisplay.SetComboUIData(comboUIData);
        }
    }

    public void ResetComboRotation()
    {
        if (m_comboDisplay != null)
        {
            m_comboDisplay.ResetRotation();
        }

        // ComboIconAnimator または AnimatedComboIconDisplay のどちらでも対応
        if (m_comboIconAnimator is ComboIconAnimator sprite)
        {
            sprite.ResetRotation();
        }
        else if (m_comboIconAnimator is AnimatedComboIconDisplay animated)
        {
            animated.ResetRotation();
        }

        // RateDisplay の回転をリセット
        if (m_spriteRateDisplay != null)
        {
            m_spriteRateDisplay.ResetRotation();
        }

        if (m_animatedRateDisplay != null)
        {
            m_animatedRateDisplay.ResetRotation();
        }
    }

    public void ClearCombo()
    {
        m_comboDisplay?.Clear();
    }

    public void ClearRate()
    {
        if (m_spriteRateDisplay != null)
        {
            m_spriteRateDisplay.Clear();
        }

        if (m_animatedRateDisplay != null)
        {
            m_animatedRateDisplay.Clear();
        }
    }

    public void SetComboActive(bool isActive)
    {
        if (m_comboDisplay != null)
        {
            m_comboDisplay.gameObject.SetActive(isActive);
        }
    }

    public void SetRateActive(bool isActive)
    {
        if (m_spriteRateDisplay != null)
        {
            m_spriteRateDisplay.gameObject.SetActive(isActive);
        }

        if (m_animatedRateDisplay != null)
        {
            m_animatedRateDisplay.gameObject.SetActive(isActive);
        }
    }

    public void SetComboNumber(int combo, bool playAnimation)
    {
        if (m_comboDisplay == null)
        {
            return;
        }

        m_comboDisplay.SetNumber(combo, playAnimation);
    }

    public void SetRateNumber(int rate, bool playAnimation)
    {
        if (m_spriteRateDisplay != null)
        {
            m_spriteRateDisplay.SetRate(rate, playAnimation);
        }

        if (m_animatedRateDisplay != null)
        {
            m_animatedRateDisplay.SetRate(rate, playAnimation);
        }
    }

    public void SetScoreNumber(int score, bool playAnimation)
    {
        if (m_scoreDisplay == null)
        {
            return;
        }

        m_scoreDisplay.SetNumber(score, playAnimation);
    }

    public bool TryShowScoreDisplay(int score)
    {
        if (m_scoreDisplay == null)
        {
            return false;
        }

        m_scoreDisplay.gameObject.SetActive(true);
        m_scoreDisplay.SetNumber(score, false);
        return true;
    }

    public void HideScoreDisplay()
    {
        if (m_scoreDisplay == null)
        {
            return;
        }

        m_scoreDisplay.gameObject.SetActive(false);
        m_scoreDisplay.ResetRotation();
    }

    public bool TryGetComboDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine)
    {
        if (m_comboDisplay == null)
        {
            routine = null;
            return false;
        }

        routine = RotateTransform(m_comboDisplay.transform, fromAngle, toAngle, duration);
        return true;
    }

    public bool TryGetComboIconRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine)
    {
        if (m_comboIconAnimator == null)
        {
            routine = null;
            return false;
        }

        // ComboIconAnimator または AnimatedComboIconDisplay のどちらでも対応
        if (m_comboIconAnimator is ComboIconAnimator sprite)
        {
            routine = sprite.RotateIcon(fromAngle, toAngle, duration);
            return true;
        }
        else if (m_comboIconAnimator is AnimatedComboIconDisplay animated)
        {
            routine = animated.RotateIcon(fromAngle, toAngle, duration);
            return true;
        }

        routine = null;
        return false;
    }

    public bool TryGetScoreDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine)
    {
        if (m_scoreDisplay == null)
        {
            routine = null;
            return false;
        }

        routine = RotateTransform(m_scoreDisplay.transform, fromAngle, toAngle, duration);
        return true;
    }

    public void StartComboBlink(int combo, int rate)
    {
        if (m_isComboBlinking)
        {
            return;
        }

        if (m_comboDisplay != null)
        {
            m_comboDisplay.StartBlink(combo);
        }

        // ComboIconAnimator または AnimatedComboIconDisplay のどちらでも対応
        if (m_comboIconAnimator is ComboIconAnimator sprite)
        {
            sprite.StartBlinking(true);
        }
        else if (m_comboIconAnimator is AnimatedComboIconDisplay animated)
        {
            animated.StartBlinking(true);
        }

        // RateDisplay の点滅
        if (m_spriteRateDisplay != null)
        {
            m_spriteRateDisplay.PlayBlinkAnimation(rate, true);
        }

        if (m_animatedRateDisplay != null)
        {
            m_animatedRateDisplay.PlayBlinkAnimation(rate, true);
        }

        m_isComboBlinking = true;
    }

    public void StopComboBlink()
    {
        if (!m_isComboBlinking)
        {
            return;
        }

        if (m_comboDisplay != null)
        {
            m_comboDisplay.StopBlink();
        }

        // ComboIconAnimator または AnimatedComboIconDisplay のどちらでも対応
        if (m_comboIconAnimator is ComboIconAnimator sprite)
        {
            sprite.StopBlinking();
        }
        else if (m_comboIconAnimator is AnimatedComboIconDisplay animated)
        {
            animated.StopBlinking();
        }

        // RateDisplay の点滅停止
        if (m_spriteRateDisplay != null)
        {
            m_spriteRateDisplay.StopAnimation();
        }

        if (m_animatedRateDisplay != null)
        {
            m_animatedRateDisplay.StopAnimation();
        }

        m_isComboBlinking = false;
    }

    /// <summary>
    /// Transform の回転コルーチン（MultiDigitNumberDisplay.RotateAllDigits の代替）
    /// </summary>
    private IEnumerator RotateTransform(Transform target, float fromAngle, float toAngle, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            float angle = Mathf.Lerp(fromAngle, toAngle, t);
            target.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }

        target.localRotation = Quaternion.Euler(0f, toAngle, 0f);
    }
}
