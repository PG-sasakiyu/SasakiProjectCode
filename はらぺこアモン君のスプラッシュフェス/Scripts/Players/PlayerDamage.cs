using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private PlayerState m_playerState = null;

    [SerializeField]
    private Rigidbody m_playerRigidbody = null;

    [SerializeField]
    private Renderer[] m_playerObject = new Renderer[m_playerModelCount];

    private const int m_playerModelCount = 6;

    private float m_damageTimer = 0.0f;
    private float m_invisivleTimer = 0.0f;
    private float m_blinkTimer = 0.0f;
    private float m_blinkInterval = 0.1f;

    private bool m_isInvisivle = false;
    private bool m_isDamaged = false;

    private void Update()
    {
        CountDamageTime();
        PlayerBlink();
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Enemy" && !m_isInvisivle)
        {
            StartDamage(collision.transform);
        }
    }

    public void StartDamage(Transform transform)
    {
        if (m_isInvisivle)
        {
            return;
        }
        GetReflection(transform);
        m_damageTimer = m_playerData.Players.StunTime;
        m_invisivleTimer = m_playerData.Players.InvisivleTime;
        m_playerState.SetCanMove(false);
        m_isInvisivle = true;
        m_isDamaged = true;
    }

    private void CountDamageTime()
    {
        if (m_damageTimer > 0.0f)
        {
            m_damageTimer -= Time.deltaTime;
        }
        else if (m_isDamaged)
        {
            m_playerState.SetCanMove(true);
            m_isDamaged = false;
        }

        if (m_invisivleTimer > 0.0f)
        {
            m_invisivleTimer -= Time.deltaTime;
        }
        else
        {
            m_isInvisivle = false;
        }
    }

    private void GetReflection(Transform enemy)
    {
        var reflectDir = (transform.position - enemy.position).normalized;
        m_playerRigidbody.AddForce(reflectDir * m_playerData.Players.DamageForce, ForceMode.Impulse);
    }

    private void PlayerBlink()
    {
        var level = m_playerState.PlayerChangerLevel;
        if (m_isInvisivle)
        {
            m_blinkTimer += Time.deltaTime;
            if (m_blinkTimer >= m_blinkInterval)
            {
                m_blinkTimer = 0.0f;
                m_playerObject[level * 2].enabled = !m_playerObject[level * 2].enabled;
                m_playerObject[level * 2 + 1].enabled = !m_playerObject[level * 2 + 1].enabled;
            }
        }
        else
        {
            m_playerObject[level * 2].enabled = true;
            m_playerObject[level * 2 + 1].enabled = true;
        }
    }
}