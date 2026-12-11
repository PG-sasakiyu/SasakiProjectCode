using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private PlayerState m_playerState = null;

    [SerializeField]
    private ControllerManager m_controllerManager = null;

    [SerializeField]
    private PlayerShotMover m_playerShotMover = null;

    [SerializeField]
    private PlayerRotation m_playerRotation = null;

    [SerializeField]
    private PlayerAnimationManager m_playerAnimationManager = null;

    private Vector2 m_stickValue = Vector2.zero;
    private bool m_isStartCharge = false;


    private void Update()
    {
        
        if (!m_playerState.IsCanMove)
        {
            return;
        }
        m_playerRotation.RotatePlayer(m_controllerManager.GetJoyconStickValue());
        SodaForceValue();

        //SodaShot
        if (m_controllerManager.GetJoyconButton(ControllerManager.ActionType.Shot, ControllerManager.InputType.KeyStay))
        {
            m_playerState.ShakeStateUpdate(m_playerData.Soda.Charge * Time.deltaTime);
            m_playerAnimationManager.IsCharging();
            if(m_playerState.SodaCharge >= m_playerData.Soda.ChargeMax)
            {
                m_playerAnimationManager.ChangeAnimationState(PlayerAnimationManager.AnimationState.IdleChargeMax);
            }
        }

        if (m_controllerManager.GetJoyconButton(ControllerManager.ActionType.Shot, ControllerManager.InputType.KeyUp))
        {
            m_playerShotMover.PlayerMoveShotSet(m_stickValue);
            m_playerState.ChangeIsShot(false);
            m_playerAnimationManager.IsNotCharging();
        }    
    }


    private void SodaForceValue()
    {
        Vector2 joyconStick = m_controllerManager.GetJoyconStickValue();
        
        if (joyconStick == Vector2.zero)
        {
            return ;
        }
        m_stickValue = new Vector3(joyconStick.x, joyconStick.y, 0.0f) ;
    }
}
