using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// フルコンボ時のUI表示およびエフェクト制御
/// </summary>
public class FullComboUI : MonoBehaviour
{
    [SerializeField]
    private ScoreUIData m_scoreUIData = null;

    [SerializeField]
    private PlayerManager m_playerManager = null;

    [SerializeField]
    private Transform m_effectTransform = null;

    [SerializeField]
    private Image[] m_comboSprites = new Image[2];

    [SerializeField]
    private Image[] m_comboMax = new Image[2];

    [SerializeField]
    private int[] m_comboLevel = new int[3];

    private bool m_isCombo = false;

    //状態監視用キャッシュ
    private int m_lastCombo = -1;
    private int m_lastLevel = -1;

    /// <summary>
    /// 毎フレームのコンボ数とレベルの監視
    /// </summary>
    private void Update()
    {
        int currentCombo = CoinCounter.Instance.CurrentCombo;
        int currentLevel = CoinCounter.Instance.CurrentLevel;

        if (currentCombo <= 1)
        {
            m_isCombo = false;
        }

        //コンボ数またはレベルが変化したフレームのみUI更新
        if (currentCombo != m_lastCombo || currentLevel != m_lastLevel)
        {
            m_lastCombo = currentCombo;
            m_lastLevel = currentLevel;

            UpdateComboDisplay(currentCombo, currentLevel);
        }

        CheckComboEffect(currentCombo, currentLevel);
    }

    /// <summary>
    /// 現在のコンボ数および目標コンボ数のUI更新
    /// </summary>
    private void UpdateComboDisplay(int currentCombo, int level)
    {
        SetDigitUI(currentCombo, m_comboMax);

        int targetCombo = GetTargetCombo(level);
        SetDigitUI(targetCombo, m_comboSprites);
    }

    /// <summary>
    /// レベルに応じた目標コンボ数の取得
    /// </summary>
    private int GetTargetCombo(int level)
    {
        //配列範囲外アクセス防止のため制限
        int safeLevel = Mathf.Clamp(level, 0, m_comboLevel.Length - 1);
        return m_comboLevel[safeLevel];
    }

    /// <summary>
    /// 目標コンボ達成時のエフェクトおよびサウンド再生の判定
    /// </summary>
    private void CheckComboEffect(int currentCombo, int level)
    {
        int targetCombo = GetTargetCombo(level);

        if (currentCombo >= targetCombo && !m_isCombo)
        {
            m_isCombo = true;
            PlayEffectAndSound();
        }
    }

    /// <summary>
    /// エフェクトの生成と各種サウンドの再生処理
    /// </summary>
    private void PlayEffectAndSound()
    {
        var effect = Instantiate(m_effectTransform, m_playerManager.Player.transform.parent);
        effect.transform.position = m_playerManager.Player.transform.position;

        var effectScript = effect.GetComponent<PlayCrackerEffect>();
        if (effectScript != null)
        {
            effectScript.PlayEffect();
        }

        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Cracker2);
        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Cracker3);
        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.BigClap);
    }

    /// <summary>
    /// 2桁の数値を算出して対象のUI画像に適用
    /// </summary>
    private void SetDigitUI(int value, Image[] images)
    {
        int ones = value % 10;
        int tens = (value / 10) % 10;

        Sprite[] sprites = m_scoreUIData.SpritesInfo.ScoreSprite;

        //1の位の反映
        images[0].enabled = true;
        images[0].sprite = sprites[ones];

        //10の位の反映
        if (value >= 10)
        {
            images[1].enabled = true;
            images[1].sprite = sprites[tens];
        }
        else
        {
            images[1].enabled = false;
        }
    }
}