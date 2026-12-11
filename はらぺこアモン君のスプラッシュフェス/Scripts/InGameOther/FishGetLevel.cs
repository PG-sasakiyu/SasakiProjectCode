using UnityEngine;

/// <summary>
/// プレイヤーレベルに応じた魚の状態変化とマテリアル制御
/// </summary>
public class FishGetLevel : MonoBehaviour
{
    [SerializeField]
    private EnergyFishMove m_energyFishMove = null;

    [SerializeField]
    private Coin m_coin = null;

    [SerializeField]
    private PlayerDetector m_playerDetector = null;

    [SerializeField]
    private Renderer m_renderer = null;

    [SerializeField]
    private Material m_material = null;

    [SerializeField]
    private Material m_sadMaterial = null;

    private int m_playerLevel = 0;
    private bool m_isChange = false;

    //検知状態の変動キャッシュ
    private bool m_lastDetectedState = false;

    public bool IsChange { get { return m_isChange; } }
    public int PlayerLevel { get { return m_playerLevel; } }

    private void OnEnable()
    {
        CoinCounter.LevelUpEvent += OnLevelUp;
    }

    private void OnDisable()
    {
        CoinCounter.LevelUpEvent -= OnLevelUp;
    }

    private void OnLevelUp(int level)
    {
        m_playerLevel = level;
        Debug.Log("Player Level Up: " + m_playerLevel);
    }

    /// <summary>
    /// 状態の判定とマテリアルの更新
    /// </summary>
    private void FixedUpdate()
    {
        CheckLevelThreshold();

        if (m_isChange)
        {
            UpdateMaterialByDetection();
        }
    }

    /// <summary>
    /// 目標レベル到達時の初回状態更新
    /// </summary>
    private void CheckLevelThreshold()
    {
        if (m_playerLevel >= m_coin.SelfLevel && !m_isChange)
        {
            m_isChange = true;
            m_renderer.material = m_material;
            m_energyFishMove.SetCanEscape();
        }
    }

    /// <summary>
    /// プレイヤーの検知状態に応じたマテリアル切り替え
    /// </summary>
    private void UpdateMaterialByDetection()
    {
        bool isDetected = m_playerDetector.IsDetectedPlayer;

        if (isDetected != m_lastDetectedState)
        {
            m_lastDetectedState = isDetected;
            m_renderer.material = isDetected ? m_sadMaterial : m_material;
        }
    }
}