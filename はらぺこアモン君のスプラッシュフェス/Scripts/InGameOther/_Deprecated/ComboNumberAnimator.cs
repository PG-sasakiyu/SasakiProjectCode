using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// コンボ数の連番アニメーションを制御するクラス
/// イベントを受信してSpriteAnimatorに再生指示
/// </summary>
public class ComboNumberAnimator : MonoBehaviour
{
    [SerializeField]
    private SpriteAnimator m_spriteAnimator;
    
    [SerializeField]
    private ComboUIObjectData m_comboUIData;
    
    [SerializeField]
    [Tooltip("最大コンボ到達後も毎回アニメーション再生")]
    private bool m_replayOnMaxCombo = true;
    
    private int m_currentComboLevel = -1;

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
        if (comboCount <= 1 || m_comboUIData == null || m_spriteAnimator == null)
        {
            return;
        }

        int comboLevel = Mathf.Min(comboCount - 2, m_comboUIData.ComboNumSprites.Count - 1);
        
        // 最大コンボ到達時の判定
        bool isMaxCombo = comboLevel >= m_comboUIData.ComboNumSprites.Count - 1;
        bool shouldPlay = comboLevel != m_currentComboLevel || (isMaxCombo && m_replayOnMaxCombo);
        
        if (shouldPlay)
        {
            m_currentComboLevel = comboLevel;
            PlayComboAnimation(comboLevel);
        }
    }

    private void PlayComboAnimation(int comboLevel)
    {
        if (comboLevel < 0 || comboLevel >= m_comboUIData.ComboNumSprites.Count)
        {
            return;
        }

        var spriteArray = m_comboUIData.ComboNumSprites[comboLevel];
        if (spriteArray != null && spriteArray.items != null && spriteArray.items.Length > 0)
        {
            m_spriteAnimator.Play(spriteArray.items, false);
        }
    }
}
