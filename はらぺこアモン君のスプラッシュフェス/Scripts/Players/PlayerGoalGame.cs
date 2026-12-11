using UnityEngine;

public class PlayerGoalGame : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ControllerManager m_controllerManager;
    [SerializeField] private Rigidbody m_rigidbody;

    [Header("Charge Settings")]
    [SerializeField] private float m_chargeTime  = 0.0f; // 振れる制限時間
    [SerializeField] private float m_maxPower    = 0.0f; // 最大溜めパワー
    [SerializeField] private float m_upPower     = 0.0f; // 上方向補正
    [SerializeField] private float Timer         = 0.0f; // 経過時間  

    [Header("Debug")]
    [SerializeField] private bool m_debugLog = true;

    private float m_timer       = 0.0f;
    private float m_chargePower = 0.0f;

    private bool m_isCharging = true;
    private bool m_isFlying   = false;

    private Vector3 m_startPos;

    private void Awake()
    {
        if (!m_rigidbody)
            m_rigidbody = GetComponent<Rigidbody>();

        m_startPos = transform.position;
    }

    private void Update()
    {
        if (!m_isCharging) return;

        m_timer += Time.deltaTime;

        float shake = m_controllerManager.GetJoyconShake();
        m_chargePower += shake;
        m_chargePower = Mathf.Clamp(m_chargePower, 0f, m_maxPower);

        if (m_debugLog)
        {
            Debug.Log($"Charge : {m_chargePower:F2}");
        }

        if (m_timer >= m_chargeTime)
        {
            Fire();
            m_isCharging = false;
            m_isFlying = true;
        }
    }

    /// <summary>
    /// 一発発射（Impulseのみ）
    /// </summary>
    private void Fire()
    {
        Vector3 dir = transform.forward;
        dir.y += m_upPower;
        dir.Normalize();

        m_rigidbody.AddForce( dir * m_chargePower * 2.0f,ForceMode.Impulse );

        Debug.Log($"FIRE!! Power : {m_chargePower:F2}");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!m_isFlying) return;
        if (!collision.gameObject.CompareTag("Ground")) return;

        m_isFlying = false;

        // XZ平面の飛距離を計測
        Vector3 start = new Vector3(m_startPos.x, 0f, m_startPos.z);
        Vector3 end = new Vector3(transform.position.x, 0f, transform.position.z);

        float distance = Vector3.Distance(start, end);

        Debug.Log($"飛距離 : {distance:F2} m");

        // 速度リセット（次のプレイ用）
        m_rigidbody.linearVelocity = Vector3.zero;
    }
}
