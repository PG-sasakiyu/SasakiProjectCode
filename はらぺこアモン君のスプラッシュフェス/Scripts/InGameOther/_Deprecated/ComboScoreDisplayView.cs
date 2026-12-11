using UnityEngine;
using System.Collections;

internal sealed class ComboScoreDisplayView
{
    private readonly MultiDigitNumberDisplay m_comboDisplay;
    private readonly MultiDigitNumberDisplay m_scoreDisplay;
    private readonly ComboIconAnimator m_comboIconAnimator;
    private readonly ComboScoreRateDisplay m_rateDisplay;
    private bool m_isComboBlinking;

    public ComboScoreDisplayView(MultiDigitNumberDisplay comboDisplay, MultiDigitNumberDisplay scoreDisplay, ComboIconAnimator comboIconAnimator, ComboScoreRateDisplay rateDisplay)
    {
        m_comboDisplay = comboDisplay;
        m_scoreDisplay = scoreDisplay;
        m_comboIconAnimator = comboIconAnimator;
        m_rateDisplay = rateDisplay;
    }

    public bool HasComboDisplay => m_comboDisplay != null;

    public bool HasScoreDisplay => m_scoreDisplay != null;

    public bool HasRateDisplay => m_rateDisplay != null;

    public bool IsComboBlinking => m_isComboBlinking;

    public void ApplyComboUIData(ComboUIObjectData comboUIData)
    {
        if (m_comboDisplay != null)
        {
            m_comboDisplay.SetComboUIData(comboUIData);
        }

        if (m_scoreDisplay != null)
        {
            m_scoreDisplay.SetComboUIData(comboUIData);
        }

        if (m_rateDisplay != null)
        {
            m_rateDisplay.SetComboUIData(comboUIData);
        }
    }

    public void ResetComboRotation()
    {
        if (m_comboDisplay != null)
        {
            m_comboDisplay.ResetRotation();
        }

        if (m_comboIconAnimator != null)
        {
            m_comboIconAnimator.ResetRotation();
        }

        if (m_rateDisplay != null)
        {
            m_rateDisplay.ResetRotation();
        }
    }

    public void ClearCombo()
    {
        m_comboDisplay?.Clear();
    }

    public void ClearRate()
    {
        m_rateDisplay?.Clear();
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
        if (m_rateDisplay != null)
        {
            m_rateDisplay.gameObject.SetActive(isActive);
        }
    }

    public void SetComboNumber(int combo, bool playAnimation)
    {
        if (m_comboDisplay == null)
        {
            return;
        }

        if (playAnimation)
        {
            m_comboDisplay.PlayAllDigitsAnimation(combo, false);
        }
        else
        {
            m_comboDisplay.SetNumber(combo, false);
        }
    }

    public void SetRateNumber(int rate, bool playAnimation)
    {
        if (m_rateDisplay == null)
        {
            return;
        }

        m_rateDisplay.SetRate(rate, playAnimation);
    }

    public void SetScoreNumber(int score, bool playAnimation)
    {
        if (m_scoreDisplay == null)
        {
            return;
        }

        if (playAnimation)
        {
            m_scoreDisplay.PlayAllDigitsAnimation(score, false);
        }
        else
        {
            m_scoreDisplay.SetNumber(score, false);
        }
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

        routine = m_comboDisplay.RotateAllDigits(fromAngle, toAngle, duration);
        return true;
    }

    public bool TryGetComboIconRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine)
    {
        if (m_comboIconAnimator == null)
        {
            routine = null;
            return false;
        }

        routine = m_comboIconAnimator.RotateIcon(fromAngle, toAngle, duration);
        return true;
    }

    public bool TryGetScoreDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine)
    {
        if (m_scoreDisplay == null)
        {
            routine = null;
            return false;
        }

        routine = m_scoreDisplay.RotateAllDigits(fromAngle, toAngle, duration);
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
            m_comboDisplay.PlayBlinkAnimation(combo, true);
        }

        if (m_comboIconAnimator != null)
        {
            m_comboIconAnimator.StartBlinking(true);
        }

        if (m_rateDisplay != null)
        {
            m_rateDisplay.PlayBlinkAnimation(rate, true);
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
            m_comboDisplay.StopAnimation();
        }

        if (m_comboIconAnimator != null)
        {
            m_comboIconAnimator.StopBlinking();
        }

        if (m_rateDisplay != null)
        {
            m_rateDisplay.StopAnimation();
        }

        m_isComboBlinking = false;
    }
}
