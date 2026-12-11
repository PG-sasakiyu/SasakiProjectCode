using UnityEngine;

/// <summary>
/// エネルギーフィッシュの移動を制御するクラス
/// 複数の移動モード（待機、往復、ループ、逃走など）を実装
/// 
/// 【引継ぎ用説明】
/// 壁破壊時にEnergyFishSpawnerから生成・管理されるコンポーネント
/// IPoolableを実装しており、プール取得・返却時に初期化される
/// 
/// 【重要な特性】
/// - 複数の移動モード（EnergyFishMoveMode）を切り替え可能
/// - 一定時間後にBackモードに自動遷移
/// - プレイヤー検出時にEscapeモードに遷移
/// - ForcedMoveで生成直後に強制移動
/// 
/// 【パラメータ説明】
/// - m_initMoveMode: Start時の初期モード
/// - m_changeDirectionPoints: 往復/ループ移動の経由点配列
/// - m_canEscape: 逃走機能の有効/無効
/// - m_lifeTime: プール返却まで生存する時間
/// 
/// 【内部コンポーネント】
/// - EnergyFishMoveController: 移動ロジック管理
/// - PooledObjectLifetimeManager: 生存時間管理
/// - PlayerDetector: プレイヤー検出
/// - EnemyMove: 低レベルの移動処理
/// 
/// 【ライフサイクル】
/// Spawn → Start → Update（移動実行）→ LifetimeExpired → OnReturnToPool
/// </summary>
public class EnergyFishMove : MonoBehaviour, IPoolable
{
    [SerializeField]
    private EnergyFishMoveMode m_initMoveMode;
    [SerializeField]
    private Vector3[] m_changeDirectionPoints;
    [SerializeField]
    private bool m_canEscape;
    [SerializeField]
    private PlayerDetector m_playerDetector;
    [SerializeField]
    private SphereCollider m_playerDetectorCollider;
    [SerializeField]
    private float m_detectRadiusOnEscape = 5f;
    [SerializeField]
    private float m_detectRadiusOnOther = 3f;
    [SerializeField]
    private EnemyMove m_enemyMove;
    [SerializeField]
    private float m_lifeTime = 30f;

    private EnergyFishMoveMode m_currentMoveMode;
    private InGameTimer m_inGameTimer;
    private System.Action<EnergyFishMove> m_onReturnToPoolCallback;
    private bool m_isInitialized = false;
    private bool m_isPooled = false;

    // 分離されたコンポーネント
    private EnergyFishMoveController m_moveController;
    private PooledObjectLifetimeManager m_lifetimeManager;

    private void Awake()
    {
        if (!m_isInitialized)
        {
            InitializeComponents();
            m_isInitialized = true;
        }
    }

    private void Start()
    {
        if (!m_isPooled)
        {
            m_currentMoveMode = m_initMoveMode;
            m_moveController.SetReturnPosition(transform.position);
            m_lifetimeManager.RecordSpawnTime();
        }
    }

    private void InitializeComponents()
    {
        if (m_inGameTimer == null)
        {
            m_inGameTimer = FindFirstObjectByType<InGameTimer>();
        }

        if (m_enemyMove == null)
        {
            m_enemyMove = GetComponent<EnemyMove>();
            if (m_enemyMove == null && (m_currentMoveMode != EnergyFishMoveMode.Stay || m_canEscape))
            {
                Debug.LogError(gameObject.name + "にEnemyMoveコンポーネントがアタッチされていません。");
            }
        }

        // 移動コントローラーを初期化
        m_moveController = new EnergyFishMoveController(m_enemyMove, m_changeDirectionPoints);
        m_moveController.SetInGameTimer(m_inGameTimer);

        // 生存時間マネージャーを初期化
        m_lifetimeManager = new PooledObjectLifetimeManager(m_lifeTime);
        m_lifetimeManager.SetInGameTimer(m_inGameTimer);
        m_lifetimeManager.SetLifetimeExpiredCallback(RequestReturnToPool);
    }

    private void Update()
    {
        if (!m_isInitialized)
        {
            return;
        }

        if (m_isPooled)
        {
            m_lifetimeManager.CheckLifetime();
        }

        ProcessCurrentMode();
    }

    private void ProcessCurrentMode()
    {
        switch (m_currentMoveMode)
        {
            case EnergyFishMoveMode.Stay:
                HandleStayMode();
                break;

            case EnergyFishMoveMode.BackAndForceTrip:
                m_moveController.MoveBackAndForceTrip();
                CheckEscapeCondition();
                break;

            case EnergyFishMoveMode.LoopedTrip:
                m_moveController.MoveLoopedTrip();
                CheckEscapeCondition();
                break;

            case EnergyFishMoveMode.Back:
                HandleBackMode();
                break;

            case EnergyFishMoveMode.ForcedMove:
                HandleForcedMoveMode();
                break;

            case EnergyFishMoveMode.Escape:
                HandleEscapeMode();
                break;
        }
    }

    private void HandleStayMode()
    {
        if (m_playerDetector != null && m_playerDetector.IsDetectedPlayer && m_canEscape)
        {
            TransitionToEscapeMode();
        }
    }

    private void HandleBackMode()
    {
        if (m_moveController.MoveBack())
        {
            m_currentMoveMode = m_initMoveMode;
            SetDetectorRadius(m_detectRadiusOnOther);
        }
        CheckEscapeCondition();
    }

    private void HandleForcedMoveMode()
    {
        if (!m_moveController.MoveForcedMove())
        {
            // 強制移動終了後、Backモードに遷移
            m_currentMoveMode = EnergyFishMoveMode.Back;
            
            // 即座に逃走条件をチェック（プレイヤーが範囲内にいる場合は逃走モードへ） 
            CheckEscapeCondition();
        }
    }

    private void HandleEscapeMode()
    {
        if (m_playerDetector != null && m_playerDetector.Player != null)
        {
            var playerPos = m_playerDetector.Player.transform.position;
            m_moveController.MoveEscape(playerPos);
        }

        if (m_playerDetector != null && !m_playerDetector.IsDetectedPlayer)
        {
            SetDetectorRadius(m_detectRadiusOnOther);
            m_currentMoveMode = EnergyFishMoveMode.Back;
        }
    }

    private void CheckEscapeCondition()
    {
        if (m_playerDetector != null && m_playerDetector.IsDetectedPlayer && m_canEscape)
        {
            m_moveController.SetReturnPosition(transform.position);
            TransitionToEscapeMode();
        }
    }

    private void TransitionToEscapeMode()
    {
        SetDetectorRadius(m_detectRadiusOnEscape);
        m_currentMoveMode = EnergyFishMoveMode.Escape;
    }

    private void SetDetectorRadius(float radius)
    {
        if (m_playerDetectorCollider != null)
        {
            m_playerDetectorCollider.radius = radius;
        }
    }

    private void RequestReturnToPool()
    {
        m_onReturnToPoolCallback?.Invoke(this);
    }

    public void SetForcedMove(Vector2 dir, float time)
    {
        if (!m_isInitialized)
        {
            InitializeComponents();
            m_isInitialized = true;
        }

        if (m_enemyMove == null)
        {
            Debug.LogError($"{gameObject.name}: EnemyMoveコンポーネントが見つかりません。強制移動を設定できません。");
            return;
        }
        
        m_currentMoveMode = EnergyFishMoveMode.ForcedMove;
        m_moveController.SetForcedMove(dir, time);
    }

    public void SetReturnToPoolCallback(System.Action<EnergyFishMove> callback)
    {
        m_onReturnToPoolCallback = callback;
    }

    public void SetCanEscape()
    {
        m_canEscape = true;
    }

    #region IPoolable Implementation

    public void OnSpawnFromPool()
    {
        if (!m_isInitialized)
        {
            InitializeComponents();
            m_isInitialized = true;
        }

        m_isPooled = true;
        m_moveController.Reset();
        m_moveController.SetReturnPosition(transform.position);
        m_lifetimeManager.RecordSpawnTime();
        SetDetectorRadius(m_detectRadiusOnOther);
    }

    public void OnReturnToPool()
    {
        m_moveController.StopMovement();
        m_currentMoveMode = EnergyFishMoveMode.Stay;
        m_onReturnToPoolCallback = null;
        m_lifetimeManager.Reset();
    }

    #endregion
}
