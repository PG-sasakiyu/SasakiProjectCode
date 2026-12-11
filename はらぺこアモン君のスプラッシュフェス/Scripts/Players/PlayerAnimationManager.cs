using UnityEngine;

public class PlayerAnimationManager : MonoBehaviour
{
    [SerializeField]
    private Animator[] m_animator = new Animator[m_playerModelCount];

    [SerializeField]
    private PlayerState m_playerState = null;

    [SerializeField]
    private PlayerData m_playerData = null;

    private const int m_playerModelCount = 3;

    public enum AnimationState
    {
        Idle,
        ForCharge,
        Charge,
        Splash,
        IdleCharge,
        IdleChargeMax,
        InShell,
        SplashBig,
        OutShell,
        None
    }

    public void ChangeAnimationState(AnimationState state)
    {
        for(int i = 0; i < m_playerModelCount; i++)
        {
            m_animator[i].SetInteger("AnimationState", (int)state);
        }
    }

        
    public void IsCharging()
    {
        if (m_animator[0].GetInteger("AnimationState") == (int)AnimationState.Idle ||
            m_animator[0].GetInteger("AnimationState") == (int)AnimationState.OutShell)
        {
            ChangeAnimationState(AnimationState.ForCharge);
        }
        else if (m_animator[0].GetInteger("AnimationState") == (int)AnimationState.IdleCharge ||
                 m_animator[0].GetInteger("AnimationState") == (int)AnimationState.IdleChargeMax)
        {
            ChangeAnimationState(AnimationState.Charge);
        }
    }

    public void IsNotCharging()
    {
        if (m_animator[0].GetInteger("AnimationState") == (int)AnimationState.ForCharge ||
            m_animator[0].GetInteger("AnimationState") == (int)AnimationState.Charge)
        {
            if (m_playerState.SodaCharge >= m_playerData.Soda.ChargeMax)
            {
                ChangeAnimationState(AnimationState.IdleChargeMax);
            }
            else
            {
                ChangeAnimationState(AnimationState.IdleCharge);
            }
        }
    }

    public void MoveShot()
    {
        if (m_animator[0].GetInteger("AnimationState") == (int)AnimationState.IdleChargeMax)
        {
            ChangeAnimationState(AnimationState.InShell);
        }
        else
        {
            ChangeAnimationState(AnimationState.Splash);
        }
    }
}
