using UnityEngine;

/// <summary>
/// プレイヤー接近時に表示される汗アイコンの点滅制御
/// </summary>
public class FishSprite : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer m_swet = null;

    [SerializeField]
    private PlayerDetector m_playerDetector = null;

    [SerializeField]
    private FishGetLevel m_fishGetLevel = null;

    [SerializeField]
    private float m_changeTime = 0.3f;

    private float m_timer = 0.0f;
    private bool m_isSwet = false;

    /// <summary>
    /// 条件の確認および汗アイコンの表示状態の更新
    /// </summary>
    private void FixedUpdate()
    {
        if (m_swet == null || !m_fishGetLevel.IsChange)
        {
            return;
        }

        if (m_playerDetector.IsDetectedPlayer)
        {
            UpdateBlink();
        }
        else
        {
            ResetSwet();
        }
    }

    /// <summary>
    /// 設定時間に基づく汗アイコンの点滅処理
    /// </summary>
    private void UpdateBlink()
    {
        m_isSwet = true;
        m_timer += Time.fixedDeltaTime;

        if (m_timer > m_changeTime)
        {
            m_timer = 0.0f;
            m_swet.enabled = !m_swet.enabled;
        }
    }

    /// <summary>
    /// 汗アイコンの非表示と状態の初期化
    /// </summary>
    private void ResetSwet()
    {
        if (m_isSwet)
        {
            m_swet.enabled = false;
            m_isSwet = false;
            m_timer = 0.0f;
        }
    }
}