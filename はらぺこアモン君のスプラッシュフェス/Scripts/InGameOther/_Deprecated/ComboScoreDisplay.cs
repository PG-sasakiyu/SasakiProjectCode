using UnityEngine;
using System.Collections;

/// <summary>
/// コンボ数とスコア数の複数桁表示を統合管理するクラス。
/// イベントを受信してMultiDigitNumberDisplayに表示指示を出し、
/// プレイヤーの頭上にUIを追従させる。
/// 
/// 【更新】
/// CoinCounter.StateChangedを購読して状態を統合的に受け取り、
/// タイミング不整合を解消
/// スコア表示演出中でもコンボ表示はリアルタイムで更新
/// 演出終了後にScoreConfirmRequestを発火してスコア確定を通知
/// 
/// 【Animator対応】
/// UseAnimatorをtrueにすることで、Animatorベースの数字表示に切り替え可能
/// </summary>
public class ComboScoreDisplay : MonoBehaviour, IStartTask
{
    public static event System.Action<int> ComboIconShowEvent;
    public static event System.Action ComboIconHideEvent;
    public static event System.Action ScoreConfirmRequest;

    [Header("表示方式選択")]
    [SerializeField]
    [Tooltip("Animatorベースの表示を使用（false: Spriteベース）")]
    private bool m_useAnimator = false;

    [Header("Sprite版設定")]
    [SerializeField]
    private MultiDigitNumberDisplay m_comboDisplay;

    [SerializeField]
    private MultiDigitNumberDisplay m_scoreDisplay;

    [Header("Animator版設定")]
    [SerializeField]
    [Tooltip("Animatorベースのコンボ表示（UseAnimator=trueの時に使用）")]
    private AnimatedMultiDigitNumberDisplay m_animatedComboDisplay;

    [SerializeField]
    [Tooltip("Animatorベースのスコア表示（UseAnimator=trueの時に使用）")]
    private AnimatedMultiDigitNumberDisplay m_animatedScoreDisplay;

    [Header("共通設定")]
    [SerializeField]
    private ComboScoreRateDisplay m_rateDisplay;

    [SerializeField]
    [Tooltip("Sprite版のComboアイコン")]
    private ComboIconAnimator m_comboIconAnimator;

    [SerializeField]
    [Tooltip("Animator版のComboアイコン（UseAnimator=trueの時に使用）")]
    private AnimatedComboIconDisplay m_animatedComboIconAnimator;

    [SerializeField]
    [Tooltip("コンボとスコア表示で共有するUIデータ（Sprite版のみ使用）")]
    private ComboUIObjectData m_comboUIData;

    [SerializeField]
    private bool m_playAnimationOnChange = true;

    [SerializeField]
    [Tooltip("最大コンボ到達後も毎回アニメーション再生")]
    private bool m_replayOnMaxCombo = true;

    [SerializeField]
    [Tooltip("プレイヤーからのオフセット（相対位置）")]
    private Vector3 m_offsetFromPlayer = new Vector3(0f, 2f, 0f);

    [SerializeField]
    [Tooltip("ズームに応じて表示サイズを補正するか")]
    private bool m_adjustScaleByZoom = true;

    [SerializeField]
    [Tooltip("ズーム補正の基準距離（カメラZ）")]
    private float m_referenceZoom = 5f;

    [SerializeField]
    [Tooltip("ズームに応じてオフセットも補正するか")]
    private bool m_adjustOffsetByZoom = true;

    [SerializeField]
    [Tooltip("IStartTask実行優先度（小さい値ほど先に実行）")]
    private int m_startOrder = 10;

    [SerializeField]
    [Tooltip("コンボ→スコア切り替え時の回転時間（秒）")]
    private float m_rotationDuration = 0.3f;

    [SerializeField]
    [Tooltip("スコア表示の表示時間（秒）")]
    private float m_scoreDisplayDuration = 3f;

    private int m_currentCombo;
    private int m_currentScore;
    private int m_currentRate;
    private Transform m_playerTransform;
    private Coroutine m_comboBreakRoutine;
    private Camera m_targetCamera;
    private Vector3 m_baseScale;
    private Vector3 m_baseOffset;
    private Vector3 m_blinkOffset = Vector3.zero;
    private Vector3 m_baseBlinkOffset = Vector3.zero;
    
    // Sprite版
    private ComboScoreDisplayView m_displayView;
    
    // Animator版
    private AnimatedComboScoreDisplayView m_animatedDisplayView;
    
    private ComboScoreDisplayFollowController m_followController;
    private ComboScoreDisplayAnimationController m_animationController;
    private ComboScoreDisplayEventBinder m_eventBinder;

    public int StartOrder => m_startOrder;

    private bool IsComboBlinking => m_useAnimator 
        ? (m_animatedDisplayView != null && m_animatedDisplayView.IsComboBlinking)
        : (m_displayView != null && m_displayView.IsComboBlinking);

    private void Awake()
    {
        m_targetCamera = Camera.main;
        m_baseScale = transform.localScale;
        m_baseOffset = m_offsetFromPlayer;
        if (m_comboUIData != null)
        {
            m_blinkOffset = m_comboUIData.ComboBlinkOffset;
            m_baseBlinkOffset = m_blinkOffset;
        }

        if (m_targetCamera != null && m_referenceZoom <= 0f)
        {
            m_referenceZoom = Mathf.Abs(m_targetCamera.transform.position.z);
        }

        // 表示方式に応じてViewを初期化
        if (m_useAnimator)
        {
            // Animator版のComboアイコンを使用（設定されていればAnimator版、なければSprite版）
            object comboIcon = m_animatedComboIconAnimator != null 
                ? (object)m_animatedComboIconAnimator 
                : (object)m_comboIconAnimator;

            if (comboIcon is AnimatedComboIconDisplay animatedIcon)
            {
                m_animatedDisplayView = new AnimatedComboScoreDisplayView(
                    m_animatedComboDisplay, 
                    m_animatedScoreDisplay, 
                    animatedIcon, 
                    m_rateDisplay);
            }
            else
            {
                m_animatedDisplayView = new AnimatedComboScoreDisplayView(
                    m_animatedComboDisplay, 
                    m_animatedScoreDisplay, 
                    m_comboIconAnimator, 
                    m_rateDisplay);
            }
        }
        else
        {
            m_displayView = new ComboScoreDisplayView(
                m_comboDisplay, 
                m_scoreDisplay, 
                m_comboIconAnimator, 
                m_rateDisplay);
        }

        m_followController = new ComboScoreDisplayFollowController(transform, m_baseScale, m_baseOffset, m_adjustScaleByZoom, m_referenceZoom, m_adjustOffsetByZoom);
        
        // AnimationControllerにはAdapter経由でViewを渡す
        if (m_useAnimator)
        {
            m_animationController = new ComboScoreDisplayAnimationController(this, CreateAnimatorViewAdapter(), m_rotationDuration, m_scoreDisplayDuration, SetComboDisplayActive);
        }
        else
        {
            m_animationController = new ComboScoreDisplayAnimationController(this, m_displayView, m_rotationDuration, m_scoreDisplayDuration, SetComboDisplayActive);
        }
        
        m_eventBinder = new ComboScoreDisplayEventBinder(OnStateChanged, OnComboBreak, OnComboRemainTimeThresholdReached);
        InitializeDisplays();
    }

    /// <summary>
    /// AnimatedComboScoreDisplayView を ComboScoreDisplayView のインターフェースでラップ
    /// </summary>
    private IComboScoreDisplayViewAdapter CreateAnimatorViewAdapter()
    {
        return new ComboScoreDisplayViewAdapter(m_animatedDisplayView);
    }

    /// <summary>
    /// 両方のMultiDigitNumberDisplayに共有のComboUIObjectDataを設定
    /// </summary>
    private void InitializeDisplays()
    {
        if (!m_useAnimator && m_comboUIData == null)
        {
            Debug.LogWarning("ComboScoreDisplay: ComboUIObjectData is not assigned (required for Sprite mode)");
            return;
        }

        if (m_useAnimator)
        {
            m_animatedDisplayView?.ApplyComboUIData(m_comboUIData);
        }
        else
        {
            m_displayView?.ApplyComboUIData(m_comboUIData);
        }

        if (m_comboUIData != null)
        {
            m_blinkOffset = m_comboUIData.ComboBlinkOffset;
            m_baseBlinkOffset = m_blinkOffset;
        }
    }

    public void OnStartTask(GameObject context)
    {
        if (context != null)
        {
            m_playerTransform = context.transform;
        }
        else
        {
            Debug.LogWarning("ComboScoreDisplay: Player GameObject not provided in OnStartTask");
        }
    }

    private void LateUpdate()
    {
        if (m_followController == null)
        {
            return;
        }

        m_targetCamera = m_followController.UpdateFollow(m_playerTransform, m_targetCamera, IsComboBlinking, m_blinkOffset, m_baseBlinkOffset);
    }

    private void OnEnable()
    {
        m_eventBinder?.Subscribe();
    }

    private void OnDisable()
    {
        m_eventBinder?.Unsubscribe();
        StopComboBlink();
    }

    private void OnStateChanged(CoinCounterState state)
    {
        UpdateComboDisplay(state.CurrentCombo);
        UpdateRateDisplay(state.CurrentCombo, state.ComboScoreRate);
    }

    private void OnComboBreak(int comboCount, int pooledScore)
    {
        if (m_comboBreakRoutine != null)
        {
            StopCoroutine(m_comboBreakRoutine);
            m_comboBreakRoutine = null;
        }

        m_comboBreakRoutine = StartCoroutine(ComboBreakSequence(pooledScore));
    }

    private IEnumerator ComboBreakSequence(int pooledScore)
    {
        if (m_animationController != null)
        {
            yield return m_animationController.PlayComboBreakSequence(pooledScore);
        }

        m_comboBreakRoutine = null;

        Debug.Log($"[ComboScoreDisplay] スコア演出終了、スコア確定リクエストを発行");
        ScoreConfirmRequest?.Invoke();
    }

    public void UpdateComboDisplay(int combo)
    {
        bool hasDisplay = m_useAnimator 
            ? (m_animatedDisplayView != null && m_animatedDisplayView.HasComboDisplay)
            : (m_displayView != null && m_displayView.HasComboDisplay);

        if (!hasDisplay)
        {
            return;
        }

        bool comboIncreased = combo > m_currentCombo;
        if (comboIncreased)
        {
            StopComboBlink();
        }

        if (m_useAnimator)
        {
            m_animatedDisplayView.ResetComboRotation();
        }
        else
        {
            m_displayView.ResetComboRotation();
        }

        if (combo < 1)
        {
            StopComboBlink();
            
            if (m_useAnimator)
            {
                m_animatedDisplayView.ClearCombo();
            }
            else
            {
                m_displayView.ClearCombo();
            }
            
            SetComboDisplayActive(false);
            return;
        }

        SetComboDisplayActive(true);
        ComboIconShowEvent?.Invoke(combo);

        bool shouldPlay = m_playAnimationOnChange && (combo != m_currentCombo || m_replayOnMaxCombo);
        m_currentCombo = combo;

        if (m_useAnimator)
        {
            m_animatedDisplayView.SetComboNumber(combo, shouldPlay);
        }
        else
        {
            m_displayView.SetComboNumber(combo, shouldPlay);
        }
    }

    public void UpdateRateDisplay(int combo, int rate)
    {
        bool hasDisplay = m_useAnimator 
            ? (m_animatedDisplayView != null && m_animatedDisplayView.HasRateDisplay)
            : (m_displayView != null && m_displayView.HasRateDisplay);

        if (!hasDisplay)
        {
            return;
        }

        if (combo < 1)
        {
            m_currentRate = -1;
            
            if (m_useAnimator)
            {
                m_animatedDisplayView.ClearRate();
            }
            else
            {
                m_displayView.ClearRate();
            }
            
            return;
        }

        bool shouldPlay = m_playAnimationOnChange && (rate != m_currentRate || m_replayOnMaxCombo);
        m_currentRate = rate;

        if (m_useAnimator)
        {
            m_animatedDisplayView.SetRateNumber(rate, shouldPlay);
        }
        else
        {
            m_displayView.SetRateNumber(rate, shouldPlay);
        }
    }

    public void UpdateScoreDisplay(int score)
    {
        bool hasDisplay = m_useAnimator 
            ? (m_animatedDisplayView != null && m_animatedDisplayView.HasScoreDisplay)
            : (m_displayView != null && m_displayView.HasScoreDisplay);

        if (!hasDisplay)
        {
            return;
        }

        m_currentScore = score;
        
        if (m_useAnimator)
        {
            m_animatedDisplayView.SetScoreNumber(score, m_playAnimationOnChange);
        }
        else
        {
            m_displayView.SetScoreNumber(score, m_playAnimationOnChange);
        }
    }

    private void SetComboDisplayActive(bool isActive)
    {
        if (m_useAnimator)
        {
            m_animatedDisplayView?.SetComboActive(isActive);
            m_animatedDisplayView?.SetRateActive(isActive);
        }
        else
        {
            m_displayView?.SetComboActive(isActive);
            m_displayView?.SetRateActive(isActive);
        }

        if (!isActive)
        {
            StopComboBlink();
            ComboIconHideEvent?.Invoke();
        }
    }

    private void OnComboRemainTimeThresholdReached(float remainingTime)
    {
        if (IsComboBlinking || m_currentCombo < 1)
        {
            return;
        }

        if (m_useAnimator)
        {
            m_animatedDisplayView?.StartComboBlink(m_currentCombo, m_currentRate);
        }
        else
        {
            m_displayView?.StartComboBlink(m_currentCombo, m_currentRate);
        }
    }

    private void StopComboBlink()
    {
        if (m_useAnimator)
        {
            m_animatedDisplayView?.StopComboBlink();
        }
        else
        {
            m_displayView?.StopComboBlink();
        }
    }
}
