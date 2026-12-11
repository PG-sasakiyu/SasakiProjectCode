using UnityEngine;
using UnityEngine.SceneManagement;
using System;

/// <summary>
/// CoinCounterの状態を表す構造体
/// すべての関連データを一度に通知することでタイミング不整合を防ぐ
/// </summary>
public struct CoinCounterState
{
    public int CurrentCombo;      // 現在のコンボ数
    public int PooledScore;       // 未確定スコア（コンボ中に蓄積）
    public int TotalScore;        // 確定済み総スコア
    public int CurrentLevel;      // 現在のレベル
    public bool IsComboActive;    // コンボ継続中か
    public int ComboScoreRate;    // ?????R???{?X?R?A?{??
}

/// <summary>
/// スコアとコンボを管理するシングルトンクラス
/// 
/// 【引継ぎ用説明】
/// ゲーム全体のコイン獲得管理とスコアカウント機能を持つ
/// DontDestroyOnLoadで複数シーンに渡って保持されます。
/// 
/// 【重要なイベント】
/// - StateChanged: 状態変更時に全データを通知（推奨）
/// - LevelUpEvent: レベルアップ時に発火（ShowLevelUpなどで購読）
/// - ComboBreakEvent: コンボ途切れ時に発火（演出用）
/// - ScoreChangeEvent: スコア変更時に発火（互換性のため残存）
/// - ComboChangeEvent: コンボ変更時に発火（互換性のため残存）
/// 
/// 【シーン管理】
/// - TitleScene: インスタンスを破棄
/// - MainScene: スコアをリセット
/// - GoalGameScene/ResultScene: スコアを保存
/// 
/// 【Coin.CoinCollectedEvent購読】
/// プレイヤーがコインを回収すると、OnCoinCollected()が呼ばれます
/// 
/// 【パラメータ説明】
/// - m_comboSetting: 各レベルのコンボ設定
/// - m_currentLevel: 現在のレベル（0始まり）
/// - total: 累積スコア
/// 
/// 【注意点】
/// - TotalScoreは読み取り専用プロパティ
/// - comboCheckはInGameTimer取得後に初期化される
/// - StateChangedイベントで全状態を原子的に通知（タイミング問題解決）
/// </summary>
public class CoinCounter : MonoBehaviour
{
    public static event Action<CoinCounterState> StateChanged;
    public static event Action<int> LevelUpEvent;
    public static event Action<int, int> ComboBreakEvent;
    public static event Action<float> ComboRemainTimeThresholdReached;
    
    [Obsolete("StateChangedイベントの使用を推奨")]
    public static event Action<int> ScoreChangeEvent;
    [Obsolete("StateChangedイベントの使用を推奨")]
    public static event Action<int> ComboChangeEvent;
    
    public static CoinCounter Instance { get; private set; }

    [SerializeField]
    private ComboSetting[] m_comboSetting;

    private int m_currentLevel = 0;

    private ComboCheck comboCheck;
    private bool isTimeUp = false;
    private bool m_isSubscribed = false;
    
    private int total = 0;
    private int currentScore = 0;
    private int pendingAddedScore = 0;
    private int pendingComboCount = 0;
    private bool hasPendingScore = false;

    public int TotalScore => total;
    public int CurrentCombo => comboCheck?.ComboCount ?? 0;
    public int PooledScore => currentScore;
    public int CurrentLevel => m_currentLevel;
    
    private void Awake()
    {
        isTimeUp = false;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        
        SceneManager.sceneLoaded += OnSceneLoaded;
        
        Debug.Log($"[CoinCounter] Awake: 新規作成、スコアをリセット");
        ResetGame();
    }

    private void OnEnable()
    {
        if (!m_isSubscribed)
        {
            Coin.CoinCollectedEvent += OnCoinCollected;
            InGameTimer.TimeUp += OnTimeUpChanged;
            ComboScoreDisplay.ScoreConfirmRequest += OnScoreConfirmRequest;
            m_isSubscribed = true;
        }
    }

    private void Update()
    {
        if (!isTimeUp && comboCheck != null)
        {
            comboCheck.CheckTimeout();
        }
    }

    private void OnDisable()
    {
        if (m_isSubscribed)
        {
            Coin.CoinCollectedEvent -= OnCoinCollected;
            InGameTimer.TimeUp -= OnTimeUpChanged;
            ComboScoreDisplay.ScoreConfirmRequest -= OnScoreConfirmRequest;
            m_isSubscribed = false;
        }
    }
    
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
        ReleaseComboCheck();
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[CoinCounter] シーンロード: {scene.name}");
        
        if (scene.name == "TitleScene")
        {
            Debug.Log($"[CoinCounter] TitleSceneを検出、GameObjectを破棄します");
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Destroy(gameObject);
            return;
        }
        
        if (scene.name == "MainScene")
        {
            Debug.Log($"[CoinCounter] MainSceneを検出、ゲームをリセット");
            ResetGame();
        }
        
        if (scene.name == "GoalGameScene"||scene.name =="ResultScene")
        {
            Debug.Log($"[CoinCounter] GoalGameSceneを検出、スコアを保存");
            GameSessionData.SaveScore(total);
        }
    }
    
    private void ResetGame()
    {
        ReleaseComboCheck();
        total = 0;
        currentScore = 0;
        pendingAddedScore = 0;
        pendingComboCount = 0;
        hasPendingScore = false;
        m_currentLevel = 0;

        GameSessionData.ResetScore();
        InitializeComboCheck();
        
        NotifyStateChanged();
    }
    
    private void InitializeComboCheck()
    {
        InGameTimer timer = FindAnyObjectByType<InGameTimer>();
        if (timer != null && m_comboSetting != null && m_comboSetting.Length > 0 && m_currentLevel < m_comboSetting.Length)
        {
            comboCheck = new ComboCheck(timer, m_comboSetting[m_currentLevel].ComboTimeLimit, OnComboBreak);
            comboCheck.SetRemainTimeToBlinkStart(m_comboSetting[m_currentLevel].RemainTimeToBlinkStart);
            comboCheck.ComboRemainTimeThresholdReached += OnComboRemainTimeThresholdReached;
        }
    }

    private void OnCoinCollected(int coinValue, Vector3 coinPosition)
    {
        if (isTimeUp)
        {
            return;
        }
        if (comboCheck == null)
        {
            InitializeComboCheck();
            if (comboCheck == null) return;
        }
        
        comboCheck.AddCombo();
        PoolScore(coinValue);
        
        Debug.Log($"[CoinCounter] コイン取得: Combo={comboCheck.ComboCount}, PooledScore={currentScore}, Position={coinPosition}");
        
        NotifyStateChanged();
        
#pragma warning disable CS0618
        ComboChangeEvent?.Invoke(comboCheck.ComboCount);
#pragma warning restore CS0618
    }

    private void PoolScore(int coinValue) 
    { 
        currentScore += coinValue;
    }

    private void OnScoreConfirmRequest()
    {
        if (!hasPendingScore)
        {
            return;
        }

        Debug.Log($"[CoinCounter] スコア確定: 保留スコア={pendingAddedScore}, コンボ数={pendingComboCount}");

        total += pendingAddedScore;
        hasPendingScore = false;
        pendingAddedScore = 0;
        pendingComboCount = 0;

        NotifyStateChanged();

#pragma warning disable CS0618
        ScoreChangeEvent?.Invoke(total);
#pragma warning restore CS0618

        CheckLevelUp();
    }

    private int GetComboScoreRate(int comboCount)
    {
        if (comboCount <= 0)
        {
            return 1;
        }

        if (m_comboSetting == null || m_comboSetting.Length == 0 || m_currentLevel >= m_comboSetting.Length)
        {
            return 1;
        }

        int[] rates = m_comboSetting[m_currentLevel].ScoreRateByCombo;
        if (rates == null || rates.Length == 0)
        {
            return 1;
        }

        int index = Mathf.Clamp(comboCount - 1, 0, rates.Length - 1);
        return rates[index];
    }
    
    private void CheckLevelUp()
    {
        if (m_comboSetting == null || m_comboSetting.Length == 0)
            return;
      
        if (m_currentLevel < m_comboSetting.Length && total > m_comboSetting[m_currentLevel].RequireTotalScoreToEvolve)
        {
            m_currentLevel++;
            if (m_currentLevel >= m_comboSetting.Length)
            {
                Debug.Log($"[CoinCounter] 最大レベルに到達: レベル {m_currentLevel}, スコア {total}");
                LevelUpEvent?.Invoke(m_currentLevel);
                NotifyStateChanged();
                return;
            }
            
            if (comboCheck != null)
            {
                comboCheck.SetComboTimeLimit(m_comboSetting[m_currentLevel].ComboTimeLimit);
                comboCheck.SetRemainTimeToBlinkStart(m_comboSetting[m_currentLevel].RemainTimeToBlinkStart);
            }
            Debug.Log($"[CoinCounter] レベルアップ: 新しいレベル {m_currentLevel}, スコア {total}");
            LevelUpEvent?.Invoke(m_currentLevel);
            NotifyStateChanged();
        }
    }
    
    public void ResetScore()
    {
        total = 0;
        NotifyStateChanged();
    }

    private void OnTimeUpChanged(bool timeUp)
    {
        isTimeUp = timeUp;
    }
    
    private void OnComboBreak(int comboCount)
    {
        if (hasPendingScore)
        {
            Debug.LogWarning("[CoinCounter] 前のスコア演出が完了する前に新しいコンボが途切れました。前回分を即時確定します。");
            OnScoreConfirmRequest();
        }

        int rate = GetComboScoreRate(comboCount);
        int addedScore = currentScore * rate;

        Debug.Log($"[CoinCounter] コンボが途切れました。コンボ数={comboCount}, プールスコア={currentScore}, 倍率={rate}, 加算予定スコア={addedScore}");

        pendingAddedScore = addedScore;
        pendingComboCount = comboCount;
        hasPendingScore = addedScore > 0;

        ComboBreakEvent?.Invoke(comboCount, addedScore);

        currentScore = 0;

        NotifyStateChanged();
    }
    
    private void NotifyStateChanged()
    {
        int comboCount = comboCheck?.ComboCount ?? 0;
        var state = new CoinCounterState
        {
            CurrentCombo = comboCount,
            PooledScore = currentScore,
            TotalScore = total,
            CurrentLevel = m_currentLevel,
            IsComboActive = comboCheck != null && comboCheck.ComboCount > 0,
            ComboScoreRate = GetComboScoreRate(comboCount)
        };
        
        StateChanged?.Invoke(state);
    }

    private void OnComboRemainTimeThresholdReached(float remainingTime)
    {
        ComboRemainTimeThresholdReached?.Invoke(remainingTime);
    }

    private void ReleaseComboCheck()
    {
        if (comboCheck != null)
        {
            comboCheck.ComboRemainTimeThresholdReached -= OnComboRemainTimeThresholdReached;
            comboCheck = null;
        }
    }
}
