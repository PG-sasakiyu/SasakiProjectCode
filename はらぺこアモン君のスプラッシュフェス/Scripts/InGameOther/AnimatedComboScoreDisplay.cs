using UnityEngine;
using System.Collections;

/// <summary>
/// Animator版のコンボスコア表示統合コントローラー
/// AnimatedMultiDigitNumberDisplay、AnimatedComboIconDisplay、ComboScoreRateDisplay を統合
/// ComboScoreDisplay の Animator 対応版
/// 
/// 【プレイヤー追従について】
/// PlayerGeneratorで動的に生成されるプレイヤーを追従ターゲットとして設定します。
/// IStartTaskを実装することで、PlayerGenerator実行後に自動的にプレイヤーを検索して設定します。
/// 
/// ?? 【未テスト】プレイヤー自動検索は実装済みだが動作未確認
/// TODO: PlayerGenerator との連携テストを実施すること
///       プレイヤープレハブに "Player" タグが設定されているか確認
/// 
/// ?? 【重要】AnimatorController と AnimationClip が未作成
/// TODO: 詳細は TODO_FOR_NEXT_DEVELOPER.md を参照
/// </summary>
public class AnimatedComboScoreDisplay : MonoBehaviour, IStartTask
{
    [Header("Animated Components")]
    [SerializeField]
    [Tooltip("コンボ数字表示（AnimatedMultiDigitNumberDisplay）")]
    private AnimatedMultiDigitNumberDisplay m_comboNumberDisplay;

    [SerializeField]
    [Tooltip("スコア数字表示（AnimatedMultiDigitNumberDisplay）")]
    private AnimatedMultiDigitNumberDisplay m_scoreNumberDisplay;

    [SerializeField]
    [Tooltip("コンボアイコン表示（AnimatedComboIconDisplay）")]
    private AnimatedComboIconDisplay m_comboIconDisplay;

    [SerializeField]
    [Tooltip("倍率表示（AnimatedComboScoreRateDisplay - 完全Animator版）")]
    private AnimatedComboScoreRateDisplay m_animatedRateDisplay;

    [SerializeField]
    [Tooltip("倍率表示（ComboScoreRateDisplay - 旧Sprite版・互換性のため残す）")]
    private ComboScoreRateDisplay m_spriteRateDisplay;

    [Header("Animation Settings")]
    [SerializeField]
    [Tooltip("回転アニメーション時間")]
    private float m_rotationDuration = 0.5f;

    [SerializeField]
    [Tooltip("スコア表示時間")]
    private float m_scoreDisplayDuration = 2f;

    [Header("Follow Settings")]
    [SerializeField]
    [Tooltip("追従対象のTransform（空の場合は自動検索）")]
    private Transform m_followTarget;

    [SerializeField]
    [Tooltip("追従用のカメラ")]
    private Camera m_targetCamera;

    [SerializeField]
    [Tooltip("ベース位置オフセット")]
    private Vector3 m_baseOffset = new Vector3(0f, 2f, 0f);

    [SerializeField]
    [Tooltip("ベーススケール")]
    private Vector3 m_baseScale = Vector3.one;

    [SerializeField]
    [Tooltip("ズームに応じてスケールを調整")]
    private bool m_adjustScaleByZoom = true;

    [SerializeField]
    [Tooltip("基準ズーム値")]
    private float m_referenceZoom = 10f;

    [SerializeField]
    [Tooltip("ズームに応じてオフセットを調整")]
    private bool m_adjustOffsetByZoom = true;

    [Header("Auto Follow Settings")]
    [SerializeField]
    [Tooltip("プレイヤー自動検索を有効化")]
    private bool m_autoFindPlayer = true;

    [SerializeField]
    [Tooltip("プレイヤーのタグ名（自動検索用）")]
    private string m_playerTag = "Player";

    [SerializeField]
    [Tooltip("プレイヤーが見つからない場合の再検索間隔（秒）")]
    private float m_playerSearchInterval = 0.5f;

    private AnimatedComboScoreDisplayView m_displayView;
    private IComboScoreDisplayViewAdapter m_viewAdapter;
    private ComboScoreDisplayAnimationController m_animationController;
    private ComboScoreDisplayFollowController m_followController;
    private ComboScoreDisplayEventBinder m_eventBinder;

    private Coroutine m_comboBreakSequence;
    private Coroutine m_playerSearchCoroutine;
    private bool m_isInitialized = false;

    // IStartTask実装：PlayerGenerator実行後に呼ばれる
    public int StartOrder => 10; // PlayerGenerator (StartOrder=0) の後に実行

    public void OnStartTask(GameObject context)
    {
        // PlayerGeneratorによってプレイヤーが生成された後に呼ばれる
        if (m_autoFindPlayer && m_followTarget == null)
        {
            FindAndSetPlayer();
        }
    }

    private void Awake()
    {
        InitializeComponents();
        InitializeControllers();
        m_isInitialized = true;
    }

    private void OnEnable()
    {
        m_eventBinder?.Subscribe();

        // IStartTaskで設定されていない場合、OnEnableでも試行
        if (m_autoFindPlayer && m_followTarget == null)
        {
            // 定期的に検索を試みる
            if (m_playerSearchCoroutine == null)
            {
                m_playerSearchCoroutine = StartCoroutine(SearchPlayerPeriodically());
            }
        }
    }

    private void OnDisable()
    {
        m_eventBinder?.Unsubscribe();

        if (m_playerSearchCoroutine != null)
        {
            StopCoroutine(m_playerSearchCoroutine);
            m_playerSearchCoroutine = null;
        }
    }

    private void Update()
    {
        // Follow Controller の更新
        if (m_followController != null && m_followTarget != null)
        {
            bool isBlinking = m_viewAdapter != null && m_viewAdapter.IsComboBlinking;
            m_targetCamera = m_followController.UpdateFollow(
                m_followTarget,
                m_targetCamera,
                isBlinking,
                Vector3.zero,
                Vector3.zero
            );
        }
    }

    private void InitializeComponents()
    {
        // 使用するRateDisplayを決定（Animator版を優先）
        object rateDisplay = m_animatedRateDisplay != null ? (object)m_animatedRateDisplay : (object)m_spriteRateDisplay;

        // View の構築
        if (m_animatedRateDisplay != null)
        {
            // 完全Animator版
            m_displayView = new AnimatedComboScoreDisplayView(
                m_comboNumberDisplay,
                m_scoreNumberDisplay,
                m_comboIconDisplay,
                m_animatedRateDisplay
            );
        }
        else
        {
            // 旧Sprite版のRateDisplayを使用（互換性）
            m_displayView = new AnimatedComboScoreDisplayView(
                m_comboNumberDisplay,
                m_scoreNumberDisplay,
                m_comboIconDisplay,
                m_spriteRateDisplay
            );
        }

        // Adapter の構築
        m_viewAdapter = m_displayView.AsAdapter();
    }

    private void InitializeControllers()
    {
        // Animation Controller
        m_animationController = new ComboScoreDisplayAnimationController(
            this,
            m_viewAdapter,
            m_rotationDuration,
            m_scoreDisplayDuration,
            SetComboActive
        );

        // Follow Controller（ターゲットがあれば作成）
        if (m_followTarget != null)
        {
            CreateFollowController();
        }

        // Event Binder
        m_eventBinder = new ComboScoreDisplayEventBinder(
            OnCoinCounterStateChanged,
            OnComboBreak,
            OnComboRemainTimeThresholdReached
        );
    }

    private void CreateFollowController()
    {
        m_followController = new ComboScoreDisplayFollowController(
            transform,
            m_baseScale,
            m_baseOffset,
            m_adjustScaleByZoom,
            m_referenceZoom,
            m_adjustOffsetByZoom
        );
    }

    /// <summary>
    /// プレイヤーを検索して追従ターゲットに設定
    /// </summary>
    private void FindAndSetPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag(m_playerTag);

        if (player != null)
        {
            SetFollowTarget(player.transform);
            Debug.Log($"[AnimatedComboScoreDisplay] プレイヤーを自動検出: {player.name}");

            // 定期検索を停止
            if (m_playerSearchCoroutine != null)
            {
                StopCoroutine(m_playerSearchCoroutine);
                m_playerSearchCoroutine = null;
            }
        }
        else
        {
            Debug.LogWarning($"[AnimatedComboScoreDisplay] タグ '{m_playerTag}' のプレイヤーが見つかりませんでした。");
        }
    }

    /// <summary>
    /// プレイヤーが見つかるまで定期的に検索
    /// </summary>
    private IEnumerator SearchPlayerPeriodically()
    {
        while (m_followTarget == null)
        {
            yield return new WaitForSeconds(m_playerSearchInterval);
            FindAndSetPlayer();

            // 最大10回試行したら停止
            // 無限ループを防ぐため
        }

        m_playerSearchCoroutine = null;
    }

    #region Event Handlers

    private void OnCoinCounterStateChanged(CoinCounterState state)
    {
        // コンボ数を表示
        if (state.CurrentCombo > 0)
        {
            m_viewAdapter.SetComboNumber(state.CurrentCombo, true);
            m_viewAdapter.SetComboActive(true);

            // 倍率表示
            if (m_viewAdapter.HasRateDisplay)
            {
                m_viewAdapter.SetRateNumber(state.ComboScoreRate, true);
                m_viewAdapter.SetRateActive(state.ComboScoreRate > 1);
            }
        }
        else
        {
            // コンボが0の場合は非表示
            m_viewAdapter.SetComboActive(false);
            m_viewAdapter.SetRateActive(false);
        }
    }

    private void OnComboBreak(int finalCombo, int pooledScore)
    {
        if (m_comboBreakSequence != null)
        {
            StopCoroutine(m_comboBreakSequence);
        }

        m_comboBreakSequence = StartCoroutine(m_animationController.PlayComboBreakSequence(pooledScore));
    }

    private void OnComboRemainTimeThresholdReached(float remainTime)
    {
        // コンボ残り時間が閾値に達したら点滅開始
        if (m_viewAdapter != null && !m_viewAdapter.IsComboBlinking && CoinCounter.Instance != null)
        {
            int currentCombo = CoinCounter.Instance.CurrentCombo;
            int currentRate = CoinCounter.Instance.CurrentLevel;
            m_viewAdapter.StartComboBlink(currentCombo, currentRate);
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// コンボ表示を強制的にリセット
    /// </summary>
    public void ResetComboDisplay()
    {
        m_viewAdapter?.ClearCombo();
        m_viewAdapter?.ClearRate();
        m_viewAdapter?.SetComboActive(false);
        m_viewAdapter?.SetRateActive(false);
        m_viewAdapter?.ResetComboRotation();
        m_viewAdapter?.StopComboBlink();
    }

    /// <summary>
    /// コンボUIデータを適用
    /// </summary>
    public void ApplyComboUIData(ComboUIObjectData comboUIData)
    {
        m_viewAdapter?.ApplyComboUIData(comboUIData);
    }

    /// <summary>
    /// 追従ターゲットを設定
    /// </summary>
    public void SetFollowTarget(Transform target)
    {
        m_followTarget = target;

        if (m_followController == null && target != null)
        {
            CreateFollowController();
        }
    }

    /// <summary>
    /// 追従の有効/無効を切り替え
    /// </summary>
    public void SetFollowEnabled(bool enabled)
    {
        if (!enabled)
        {
            m_followController = null;
        }
        else if (m_followTarget != null && m_followController == null)
        {
            CreateFollowController();
        }
    }

    #endregion

    private void SetComboActive(bool isActive)
    {
        m_viewAdapter?.SetComboActive(isActive);

        // 非表示時は点滅も停止
        if (!isActive && m_viewAdapter != null && m_viewAdapter.IsComboBlinking)
        {
            m_viewAdapter.StopComboBlink();
        }
    }

    #region Properties

    public AnimatedMultiDigitNumberDisplay ComboNumberDisplay => m_comboNumberDisplay;
    public AnimatedMultiDigitNumberDisplay ScoreNumberDisplay => m_scoreNumberDisplay;
    public AnimatedComboIconDisplay ComboIconDisplay => m_comboIconDisplay;
    public AnimatedComboScoreRateDisplay AnimatedRateDisplay => m_animatedRateDisplay;
    public ComboScoreRateDisplay SpriteRateDisplay => m_spriteRateDisplay;
    public Transform FollowTarget => m_followTarget;
    public bool IsFollowing => m_followTarget != null && m_followController != null;

    #endregion
}
