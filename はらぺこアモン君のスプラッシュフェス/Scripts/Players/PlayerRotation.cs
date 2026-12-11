using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField]
    private Transform m_playerTransform = null;

    [SerializeField]
    private PlayerInput m_playerInput = null;

    [SerializeField]
    private PlayerState m_playerState = null;

    private const float m_fixAngle = 180.0f;

    public void RotatePlayer(Vector2 stickValue)
    {
        if (m_playerState.IsChargeMoving)
        {
            return;
        }
        if (stickValue == Vector2.zero)
        {
            return;
        }

        if (stickValue.x < 0) 
        {
            float angle = Mathf.Atan2(stickValue.y * -1.0f, stickValue.x * -1.0f) * Mathf.Rad2Deg;
            m_playerTransform.rotation = Quaternion.Euler(0.0f, 0.0f , angle);
            m_playerTransform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        }
        else
        {
            float angle = Mathf.Atan2(stickValue.y * -1.0f, stickValue.x) * Mathf.Rad2Deg;
            m_playerTransform.rotation = Quaternion.Euler(0.0f, m_fixAngle, angle);
            m_playerTransform.localScale = new Vector3(1.0f, 1.0f, -1.0f);
        }
    }
}
