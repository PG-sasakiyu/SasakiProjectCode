using UnityEngine;
using System.Collections;

/// <summary>
/// "COMBO"アイコンの表示と連番アニメーションを制御するクラス
/// ComboScoreDisplayのイベントを購読し、階層的に制御される
/// 点滅制御は外部から StartBlinking() / StopBlinking() で制御
/// </summary>
public class ComboIconAnimator : MonoBehaviour
{
    [SerializeField]
    private GameObject m_comboIconObject;

    [SerializeField]
    private SpriteAnimator m_spriteAnimator;
    
    [SerializeField]
    private ComboUIObjectData m_comboUIData;
    
    [SerializeField]
    [Tooltip("アニメーション後にオブジェクトを非表示にするか")]
    private bool m_hideAfterAnimation = false;
    
    private bool m_isVisible = false;
    private bool m_isBlinking = false;

    private void Awake()
    {
        if (m_spriteAnimator == null)
        {
            m_spriteAnimator = GetComponent<SpriteAnimator>();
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
            // コンボ継続：点滅中の場合のみ点滅を停止
            if (m_isBlinking)
            {
                StopBlinkingAndShowLastFrame();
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
    private void ShowComboIcon()
    {
        if (m_comboUIData == null || m_spriteAnimator == null || m_comboIconObject == null)
        {
            return;
        }

        var comboSprites = GetComboIconSprites(false);
        if (comboSprites == null || comboSprites.Length == 0)
        {
            return;
        }

        // 既存のアニメーション完了コールバックを削除
        m_spriteAnimator.OnAnimationComplete -= OnAnimationComplete;

        // オブジェクトを表示
        m_comboIconObject.SetActive(true);
        m_isVisible = true;

        // アニメーション設定：アニメーション終了後の動作
        m_spriteAnimator.EndBehavior = SpriteAnimator.AnimationEndBehavior.KeepLastFrame;

        // アニメーション完了時のコールバック
        m_spriteAnimator.OnAnimationComplete += OnAnimationComplete;

        // comboAnimSprites をワンショット再生
        m_spriteAnimator.Play(comboSprites, false);
    }

    /// <summary>
    /// 点滅アニメーションを開始（外部から呼び出し）
    /// </summary>
    public void StartBlinking(bool useBlinkSprites = false)
    {
        　if (m_spriteAnimator == null || m_isBlinking)
        {
            return;
        }

        var comboSprites = GetComboIconSprites(useBlinkSprites);
        if (comboSprites != null && comboSprites.Length > 0)
        {
            m_spriteAnimator.EndBehavior = SpriteAnimator.AnimationEndBehavior.KeepLastFrame;
            m_spriteAnimator.Play(comboSprites, true);  // ← ループ再生
            m_isBlinking = true;
        }
    }

    /// <summary>
    /// 点滅アニメーションを停止（外部から呼び出し）
    /// </summary>
    public void StopBlinking()
    {
        if (m_spriteAnimator == null || !m_isBlinking)
        {
            return;
        }

        m_spriteAnimator.Stop();
        m_isBlinking = false;
    }

    /// <summary>
    /// アニメーション完了時
    /// </summary>
    private void OnAnimationComplete()
    {
        m_spriteAnimator.OnAnimationComplete -= OnAnimationComplete;
        
        // アニメーション後にオブジェクトを非表示にするか
        if (m_hideAfterAnimation)
        {
            m_comboIconObject.SetActive(false);
            m_isVisible = false;
        }
    }

    /// <summary>
    /// アイコンを非表示にする
    /// </summary>
    public void HideComboIcon()
    {
        m_comboIconObject.SetActive(false);
        m_isVisible = false;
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
    /// 点滅アニメーションを停止して最後のフレームを表示
    /// </summary>
    private void StopBlinkingAndShowLastFrame()
    {
        if (m_spriteAnimator == null || !m_isBlinking)
        {
            return;
        }

        // 通常のコンボアニメーションスプライトの最後のフレームを表示
        var comboSprites = GetComboIconSprites(false);
        if (comboSprites != null && comboSprites.Length > 0)
        {
            // アニメーションを停止
            m_spriteAnimator.Stop();
            m_isBlinking = false;
            
            // 通常スプライトで最後のフレームを表示
            m_spriteAnimator.SetFrame(comboSprites.Length - 1);
        }
        else
        {
            // フォールバック
            m_spriteAnimator.Stop();
            m_isBlinking = false;
        }
    }

    private Sprite[] GetComboIconSprites(bool useBlinkSprites)
    {
        if (m_comboUIData == null)
        {
            return null;
        }

        if (useBlinkSprites && m_comboUIData.ComboIconBlinkAnimSprites != null && m_comboUIData.ComboIconBlinkAnimSprites.Length > 0)
        {
            return m_comboUIData.ComboIconBlinkAnimSprites;
        }

        return m_comboUIData.ComboAnimSprites;
    }
}
