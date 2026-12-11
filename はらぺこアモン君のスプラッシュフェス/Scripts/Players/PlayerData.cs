using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "ScriptableObjects/PlayerData", order = 2)]
public class PlayerData : ScriptableObject
{
    [SerializeField]
    private PlayersState m_players = new PlayersState();

    [SerializeField]
    private SodaData m_sodaData = new SodaData();

    public PlayersState Players { get { return m_players; } private set { m_players = value; } }

    public SodaData Soda { get { return m_sodaData; } private set { m_sodaData = value; } }


    [System.Serializable]
    public class PlayersState
    {
        [SerializeField]
        private Vector3 m_startPos = Vector3.zero;

        [SerializeField]
        private int[] m_playerLevelUpScore = new int[3];

        [SerializeField]
        private float[] m_playerSize = new float[3];

        [SerializeField]
        private float m_stunTime = 0.0f;

        [SerializeField]
        private float m_invisivleTime = 0.0f;

        [SerializeField]
        private float m_damageForce = 0.0f;

        [SerializeField]
        private float[] m_objectScale = new float[3]; 

        public Vector3 StartPos { get { return m_startPos; } private set { m_startPos = value; } }
        public int[] PlayerLevelUpScore { get { return m_playerLevelUpScore; } }
        public float[] PlayerSize { get { return m_playerSize; } }
        public float StunTime { get { return m_stunTime; } private set { m_stunTime = value; } }
        public float InvisivleTime { get { return m_invisivleTime; } private set { m_invisivleTime = value; } }
        public float DamageForce { get { return m_damageForce; } private set { m_damageForce = value; } }
        public float[] ObjectScale { get { return m_objectScale; } }
    }

    [System.Serializable]
    public class SodaData
    {
        public enum ShotLevel
        {
            Low = 0,
            High = 1
        }

        [SerializeField]
        private float m_charge = 0.0f;

        [SerializeField]
        private float m_chargeNormal = 0.0f;

        [SerializeField]
        private float m_chargeMax = 0.0f;

        // 2íiäKà»è„Ç…ägí£ÇµÇ‚Ç∑Ç¢ÇÊÇ§îzóÒÇ≈ï€éù
        [SerializeField]
        private float[] m_shotPowers = new float[8];

        [SerializeField]
        private float[] m_moveTimes = new float[2] { 0.0f, 0.0f };

        [SerializeField]
        private float m_chargeShotTime = 0.0f;

        [SerializeField]
        private float m_requireAmount = 0.0f;

        [SerializeField]
        private float m_shotCoolTime = 0.0f;

        public float Charge { get { return m_charge; } private set { m_charge = value; } }
        public float ChargeNormal { get { return m_chargeNormal; } private set { m_chargeNormal = value; } }
        public float ChargeMax { get { return m_chargeMax; } private set { m_chargeMax = value; } }

        public float RequireAmount { get { return m_requireAmount; } private set { m_requireAmount = value; } }
        public float[] ShotPowers { get { return m_shotPowers; } }

        public float[] MoveTimes { get { return m_moveTimes; } }

        public float ChargeShotTime { get { return m_chargeShotTime; } private set { m_chargeShotTime = value; } }

        public float ShotCoolTime { get { return m_shotCoolTime; } private set { m_shotCoolTime = value; } }
    }
}