using UnityEngine;

public class PlayerShotMover : MonoBehaviour
{
    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private PlayerState m_playerState = null;

    [SerializeField]
    private ControllerManager m_controllerManager = null;

    [SerializeField]
    private PlayerEffectManager m_playerEffectManager = null;

    [SerializeField]
    private PlayerAnimationManager m_AnimationManager = null;

    [SerializeField]
    private Rigidbody m_rigidbody = null;

    private Vector2 m_stickValue = Vector2.zero;

    private bool m_isShot = false;
    private float maxCaseTimer = 0.0f;
    private float m_shotCoolTime = 0.0f;

    private float m_wallCollisionDelay = 0.05f;

    private int m_nowShotType = (int)ShotType.None;

    private enum ShotType
    {
        NoCharge,
        Normal,
        Max,
        None
    }

    /// <summary>
    /// プレイヤーを発射する処理の準備
    /// </summary>
    /// <param name="stickValue"></param>
    public void PlayerMoveShotSet(Vector2 stickValue)
    {
        if (!m_isShot && !m_playerState.IsShot)
        {
            m_stickValue = stickValue;
            m_playerState.ChangeIsShot(true);
            m_AnimationManager.MoveShot();

            if (m_playerState.SodaCharge <= m_playerData.Soda.ChargeNormal)
            {
                m_nowShotType = (int)ShotType.NoCharge;
            }
            else if(m_playerState.SodaCharge < m_playerData.Soda.ChargeMax)
            {
                m_nowShotType = (int)ShotType.Normal;
            }
            else if (m_playerState.SodaCharge >= m_playerData.Soda.ChargeMax)
            {
                m_nowShotType = (int)ShotType.Max;
                maxCaseTimer = m_playerData.Soda.ChargeShotTime;
                m_rigidbody.AddForce(m_stickValue * m_playerData.Soda.ShotPowers[0], ForceMode.Impulse);
                m_playerState.ChangeIsChargeMoving(true);
                SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.MaxShot);
                m_playerEffectManager.EffectReset((int)PlayerEffectManager.EffectType.SodaMaxShot);
                m_playerEffectManager.PlayOneEffect(PlayerEffectManager.EffectType.SodaMaxShot);
            }
        }
    }

    private void FixedUpdate()
    {
        switch (m_nowShotType)
        {
            case (int)ShotType.NoCharge:
                if (!m_isShot)
                {
                    ShotNormalCaase((int)ShotType.NoCharge);
                }
                break;

            case (int)ShotType.Normal:
                if (!m_isShot)
                {
                    ShotNormalCaase((int)ShotType.Normal);
                }
                break;

            case (int)ShotType.Max:
                ShotMaxCase((int)ShotType.Max);
                break;

            case (int)ShotType.None:
                break;
        }

        ShotCoolTime();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!m_isShot)
        {
            return;
        }

        if (maxCaseTimer > m_playerData.Soda.ChargeShotTime - m_wallCollisionDelay ||
           maxCaseTimer <= 0.0f)
        {
            return;
        }

        WallReflection();
    }

    /// <summary>
    /// 再度発射可能になるまでのクールタイム処理
    /// </summary>
    private void ShotCoolTime()
    {
        if (m_isShot)
        {
            m_shotCoolTime -= Time.fixedDeltaTime;
            if (m_shotCoolTime <= 0.0f)
            {
                m_isShot = false;
                m_shotCoolTime = m_playerData.Soda.ShotCoolTime;
            }
            return;
        }
    }

    /// <summary>
    /// 通常チャージ時の移動処理
    /// </summary>
    private void ShotNormalCaase(int level)
    {
        var moveVector = m_stickValue * m_playerData.Soda.ShotPowers[(m_playerState.PlayerChangerLevel * 3) + level];

        m_rigidbody.linearVelocity = Vector3.zero;
        m_rigidbody.AddForce(moveVector, ForceMode.Impulse);
        m_playerState.ChangeIsChargeMoving(false);
        m_playerState.SodaChargeReset();
        m_isShot = true;
        m_nowShotType = (int)ShotType.None;

        m_playerEffectManager.PlayOneEffect(PlayerEffectManager.EffectType.SodaNormalShot);
        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.NormalShot);
        m_AnimationManager.ChangeAnimationState(PlayerAnimationManager.AnimationState.Idle);
    }

    /// <summary>
    /// 最大チャージ時の移動処理
    /// </summary>
    /// <param name="level">発射の強さ</param>
    private void ShotMaxCase(int level)
    {
        maxCaseTimer -= Time.fixedDeltaTime;
        m_playerState.SodaChargeReset();
        Vector3 dir = new Vector3(m_stickValue.x, m_stickValue.y, 0.0f) * m_playerData.Soda.ShotPowers[(m_playerState.PlayerChangerLevel * 3)+ level];
        m_rigidbody.AddForce(dir, ForceMode.Acceleration);
        m_isShot = true;

        if (maxCaseTimer <= 0.0f)
        {
            m_playerState.ChangeIsChargeMoving(false);
            m_nowShotType = (int)ShotType.None;
            return;
        }
    }


    private void WallReflection()
    {
        m_playerEffectManager.EffectReset((int)PlayerEffectManager.EffectType.SodaMaxShot);
        if (m_playerState.IsChargeMoving)
        {
            m_playerEffectManager.PlayOneEffect(PlayerEffectManager.EffectType.HitWall);
            SoundManager.Instance.OnStop((int)SoundManager.Sound.MaxShot);
            SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.PlayerHit);
            m_AnimationManager.ChangeAnimationState(PlayerAnimationManager.AnimationState.OutShell);
        }
        m_nowShotType = (int)ShotType.None;
        m_playerState.ChangeIsChargeMoving(false);
        maxCaseTimer = 0.0f;
    }
}