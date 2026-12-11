using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [SerializeField]
    private ControllerManager m_controllerManager = null;

    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private PlayerEffectManager m_playerEffectManager = null;

    [SerializeField]
    private PlayerChanger m_playerChanger = null;

    [SerializeField]
    private Rigidbody m_rigidbody = null;

    private bool m_isCanMove = true;
    private bool m_isOnGround = false;
    private bool m_isStopping = false;
    private bool m_isShot = false;
    private bool m_isChargeMoving = false;
    private bool m_isChargeSoundPlayed = false;

    private int m_playerNumber = 0;
    private int m_playerScore = 0;
    private int m_playerChangeerLevel = 0;

    private float m_sodaCharge = 0f;

    private int m_shotLevel = 0;

    private Vector3 m_selfPosition = Vector3.zero;


    public bool IsCanMove { get { return m_isCanMove; } private set { m_isCanMove = value; } }
    public bool IsOnGround { get { return m_isOnGround; } private set { m_isOnGround = value; } }
    public bool IsStopping { get { return m_isStopping; } private set { m_isStopping = value; } }
    public bool IsShot { get { return m_isShot;  } private set { m_isShot = value;  } }

    public int ShotLevel { get { return m_shotLevel; } set { m_shotLevel = value; } }

    public bool IsChargeMoving { get { return m_isChargeMoving; } set { m_isChargeMoving = value; } }
    public int PlayerNumber { get { return m_playerNumber; } private set { m_playerNumber = value; } }
    public int PlayerScore { get { return m_playerScore; } set { m_playerScore = value; } }
    public int PlayerChangerLevel { get { return m_playerChangeerLevel; } set { m_playerChangeerLevel = value; } }
    public float SodaCharge { get { return m_sodaCharge; } private set { m_sodaCharge = value; } }

    private void OnEnable()
    {
        CoinCounter.LevelUpEvent += OnLevelUp;
    }

    private void OnDisable()
    {
        CoinCounter.LevelUpEvent -= OnLevelUp;
    }

    private void Update()
    {
        if (m_sodaCharge >= m_playerData.Soda.ChargeMax && !m_isChargeSoundPlayed)
        {
            SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.SodaCharged);
            m_playerEffectManager.PlayOneEffect(PlayerEffectManager.EffectType.ChargeDone);
            m_isChargeSoundPlayed = true;
        }
        else if (m_sodaCharge < m_playerData.Soda.ChargeMax && m_isChargeSoundPlayed)
        {
            m_isChargeSoundPlayed = false;
        }

    }

    private void OnLevelUp(int level)
    {
        m_playerChangeerLevel = level;
    }

    private void SetChangeLevel()
    {
        if (m_playerChangeerLevel >= m_playerData.Players.PlayerLevelUpScore.Length)
        {
            return;
        }
        if (m_playerScore >= m_playerData.Players.PlayerLevelUpScore[m_playerChangeerLevel])
        {
            m_playerChangeerLevel++;
        }
    }

    public Vector3 SelfPosition()
    {
        m_selfPosition = this.transform.position;
        return m_selfPosition;
    }

    public Vector3 GetStickValue()
    {
        var stickValue = m_controllerManager.GetJoyconStickValue();
        return new Vector3(stickValue.x, stickValue.y, 0.0f);
    }

    public void ChangeIsGround()
    {
        m_isOnGround = !m_isOnGround;
    }

    public void ChangeIsShot(bool isShot)
    {
        m_isShot = isShot;
    }

    public void ChangeIsChargeMoving(bool isChargeMoving)
    {
       m_isChargeMoving = isChargeMoving;
    }

    public void ShakeStateUpdate(float shakeCount)
    {
        m_sodaCharge += shakeCount;
    }

    public void SodaChargeReset()
    {
        m_sodaCharge = 0f;
    }

    public void SetShotLevel(int level)
    {
        m_shotLevel = level;
    }

    public void SetCanMove(bool move)
    {
        m_isCanMove = move;
    }

    public void SetRotation()
    {
        this.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
    }
}
