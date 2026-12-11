using UnityEngine;

/// <summary>
/// エネルギーフィッシュの生成を管理するクラス
/// 壁破壊イベントを受けて、指定範囲内にフィッシュを生成
/// オブジェクトプールを使用してメモリアロケーションを削減
/// 
/// 【引継ぎ用説明】
/// BreakWall.OnWallDestroyedイベントを購読し、
/// 複数のEnergyFishを効率的に生成・管理します。
/// 
/// 【重要な特徴】
/// 1. ObjectPool<EnergyFishMove>でメモリ再利用
/// 2. FrameDistributedSpawnerでフレーム分散生成（パフォーマンス対策）
/// 3. IFishSetupHandlerで初期化処理を一元管理
/// 
/// 【セットアップ】
/// - energyFishPrefab: EnergyFishMoveコンポーネント付きのPrefab
/// - minSpawnDistanceFromPlayer: フィッシュ生成の最小距離
/// - maxSpawnDistanceFromPlayer: フィッシュ生成の最大距離
/// - m_poolInitialSize: 起動時に事前生成する数（デフォルト：20）
/// - m_poolMaxSize: プール最大サイズ（デフォルト：50）
/// - m_maxSpawnPerFrame: 1フレーム最大生成数（デフォルト：5）
/// 
/// 【処理フロー】
/// Awake → 各初期化 → OnEnable → イベント登録 → 
/// OnWallDestroyed発火 → SpawnMultipleFish → フレーム分散生成
/// </summary>
public class EnergyFishSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject energyFishPrefab; // 生成するエネルギーフィッシュのプレハブ

    [SerializeField]
    private float minSpawnDistanceFromPlayer = 3f; // プレイヤーからの最小生成距離

    [SerializeField]
    private float maxSpawnDistanceFromPlayer = 10f; // プレイヤーからの最大生成距離

    [SerializeField]
    private float m_forceMoveTime = 2f; // 強制移動時間

    [Header("Object Pool Settings")]
    [SerializeField]
    [Tooltip("プールの初期サイズ（起動時に事前生成）")]
    private int m_poolInitialSize = 20;

    [SerializeField]
    [Tooltip("プールの最大サイズ（0で無制限）")]
    private int m_poolMaxSize = 50;

    [SerializeField]
    [Tooltip("1フレームあたりの最大生成数（パフォーマンス対策）")]
    private int m_maxSpawnPerFrame = 5;

    // エネルギーフィッシュのオブジェクトプール
    private ObjectPool<EnergyFishMove> m_fishPool;
    // オブジェクトプールの親オブジェクト
    private Transform m_poolParent;
    // フィッシュの位置計算処理担当クラス
    private SpawnPositionCalculator m_spawnCalculator;
    // フレーム分散スポーナー
    private FrameDistributedSpawner m_frameDistributedSpawner;
    // フィッシュセットアップハンドラー
    private IFishSetupHandler m_fishSetupHandler;
    private bool m_isSubscribed = false;

    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Awake()
    {
        InitializePool();
        InitializeCalculator();
        InitializeHandlers();
    }

    /// <summary>
    /// オブジェクトプールの初期化
    /// </summary>
    private void InitializePool()
    {
        // プール用の親オブジェクトを作成
        GameObject poolParentObj = new GameObject("EnergyFishPool");
        poolParentObj.transform.SetParent(transform);
        m_poolParent = poolParentObj.transform;

        if (energyFishPrefab == null)
        {
            Debug.LogError("EnergyFishSpawner: energyFishPrefab is not assigned!");
            return;
        }

        // Prefabからコンポーネントを取得
        var fishComponent = energyFishPrefab.GetComponent<EnergyFishMove>();
        if (fishComponent == null)
        {
            Debug.LogError("EnergyFishSpawner: energyFishPrefab does not have EnergyFishMove component!");
            return;
        }

        // オブジェクトプールを作成
        m_fishPool = new ObjectPool<EnergyFishMove>(
            fishComponent,
            m_poolParent,
            m_poolInitialSize,
            m_poolMaxSize
        );
    }

    /// <summary>
    /// 生成計算機の初期化
    /// </summary>
    private void InitializeCalculator()
    {
        m_spawnCalculator = new SpawnPositionCalculator(
            minSpawnDistanceFromPlayer,
            maxSpawnDistanceFromPlayer
        );
    }

    /// <summary>
    /// ハンドラー初期化
    /// </summary>
    private void InitializeHandlers()
    {
        m_frameDistributedSpawner = new FrameDistributedSpawner(this, m_maxSpawnPerFrame);
        m_fishSetupHandler = new EnergyFishSetupHandler();
    }

    /// <summary>
    /// イベント購読開始
    /// </summary>
    private void OnEnable()
    {
        if (!m_isSubscribed)
        {
            BreakWall.OnWallDestroyed += OnWallDestroyed;
            m_isSubscribed = true;
        }
    }

    /// <summary>
    /// イベント購読解除
    /// </summary>
    private void OnDisable()
    {
        if (m_isSubscribed)
        {
            BreakWall.OnWallDestroyed -= OnWallDestroyed;
            m_isSubscribed = false;
        }
    }

    /// <summary>
    /// クリーンアップ処理
    /// </summary>
    private void OnDestroy()
    {
        if (m_fishPool != null)
        {
            m_fishPool.Clear();
        }
    }

    /// <summary>
    /// 壁破壊イベント用エントリーポイント
    /// </summary>
    private void OnWallDestroyed(Vector3 brokenObjectPos, Vector3 playerPos, Vector3 brokenObjectScale, int fishNum)
    {
        SpawnMultipleFish(brokenObjectPos, playerPos, brokenObjectScale, fishNum);
    }

    /// <summary>
    /// 指定座標に単一のフィッシュを生成
    /// </summary>
    public void SpawnEnergyFish(Vector3 spawnPos, Vector3 playerPos)
    {
        if (m_fishPool == null)
        {
            Debug.LogWarning("EnergyFishSpawner: Pool is not initialized");
            return;
        }

        // プールからフィッシュを取得
        EnergyFishMove fish = m_fishPool.Get();

        if (fish != null)
        {
            // プールへの返却コールバックを設定
            fish.SetReturnToPoolCallback(ReturnFishToPool);

            // フィッシュをセットアップ
            m_fishSetupHandler.SetupFish(fish, spawnPos, playerPos, m_forceMoveTime);
        }
    }

    /// <summary>
    /// 複数のフィッシュを生成（フレーム分散対応）
    /// </summary>
    private void SpawnMultipleFish(Vector3 brokenObjectPos, Vector3 playerPos, Vector3 brokenObjectScale, int fishNum)
    {
        var positionGenerator = new SpawnPositionGenerator(
            m_spawnCalculator,
            brokenObjectPos,
            playerPos,
            brokenObjectScale
        );

        m_frameDistributedSpawner.Spawn(
            index => SpawnSingleFish(positionGenerator.GetNextPosition(), playerPos),
            fishNum
        );
    }

    /// <summary>
    /// 単一フィッシュをスポーン
    /// </summary>
    private void SpawnSingleFish(Vector3 spawnPos, Vector3 playerPos)
    {
        SpawnEnergyFish(spawnPos, playerPos);
    }

    /// <summary>
    /// フィッシュをプールに返却
    /// </summary>
    private void ReturnFishToPool(EnergyFishMove fish)
    {
        if (fish == null || m_fishPool == null) return;

        // IPoolableインターフェースのクリーンアップを呼び出し
        if (fish is IPoolable poolable)
        {
            poolable.OnReturnToPool();
        }

        m_fishPool.Return(fish);
    }

    /// <summary>
    /// プール統計情報をログ出力（デバッグ用）
    /// </summary>
    [ContextMenu("Log Pool Stats")]
    private void LogPoolStats()
    {
        if (m_fishPool == null)
        {
            Debug.Log("EnergyFishSpawner: Pool is not initialized");
            return;
        }

        var stats = m_fishPool.GetStats();
        Debug.Log($"EnergyFish Pool Stats - Total: {stats.TotalCount}, Available: {stats.AvailableCount}, Active: {stats.ActiveCount}");
    }
}
