using UnityEngine;

/// <summary>
/// コンボが切れそうな時に点滅アニメーションを制御するクラス
/// 残り時間を監視して、MultiDigitNumberDisplayに点滅指示
/// </summary>
public class ComboBlinkAnimator : MonoBehaviour
{
    [SerializeField]
    private MultiDigitNumberDisplay m_multiDigitNumberDisplay;
    
    [SerializeField]
    private ComboSetting m_comboSetting;
    
    [SerializeField]
    private float m_blinkThreshold = 0.5f;
    
    private ComboCheck m_comboCheck;
    private InGameTimer m_inGameTimer;
    private float m_lastComboTime = 0f;
    private bool m_isBlinking = false;

    public void Initialize(ComboCheck comboCheck, InGameTimer inGameTimer)
    {
        m_comboCheck = comboCheck;
        m_inGameTimer = inGameTimer;
    }

    private void OnEnable()
    {
        CoinCounter.ComboChangeEvent += OnComboChange;
    }

    private void OnDisable()
    {
        CoinCounter.ComboChangeEvent -= OnComboChange;
    }

    private void OnComboChange(int comboCount)
    {
        if (comboCount > 1 && m_inGameTimer != null)
        {
            m_lastComboTime = m_inGameTimer.ElapsedTime;
            
            if (m_isBlinking)
            {
                StopBlinking();
            }
        }
    }

    private void Update()
    {
        if (m_comboCheck == null || m_multiDigitNumberDisplay == null 
            || m_comboSetting == null || m_inGameTimer == null)
        {
            return;
        }

        if (m_comboCheck.ComboCount <= 1)
        {
            if (m_isBlinking)
            {
                StopBlinking();
            }
            return;
        }

        float currentTime = m_inGameTimer.ElapsedTime;
        float elapsed = currentTime - m_lastComboTime;
        float remainingTime = m_comboSetting.ComboTimeLimit - elapsed;
        
        if (remainingTime <= m_blinkThreshold && !m_isBlinking)
        {
            StartBlinking();
        }
        else if (remainingTime > m_blinkThreshold && m_isBlinking)
        {
            StopBlinking();
        }
    }

    private void StartBlinking()
    {
        if (m_comboCheck.ComboCount <= 1)
        {
            return;
        }

        // MultiDigitNumberDisplay に点滅指示
        m_multiDigitNumberDisplay.PlayBlinkAnimation(m_comboCheck.ComboCount, true);
        m_isBlinking = true;
    }

    private void StopBlinking()
    {
        // MultiDigitNumberDisplay のアニメーション停止
        m_multiDigitNumberDisplay.StopAnimation();
        m_isBlinking = false;
    }
}
