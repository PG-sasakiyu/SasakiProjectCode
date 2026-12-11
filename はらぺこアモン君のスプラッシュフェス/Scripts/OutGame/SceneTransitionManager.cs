using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    [SerializeField] private SceneFader sceneFader; // シーンフェーダー
    [SerializeField] private float fadeDuration = 1.0f; // フェードの継続時間
    [SerializeField] private LoadSceneCommand[] loadSceneCommands; // 各シーンで必要なシーン遷移コマンドのみフィールドにセットする

    [SerializeField]
    private ResultManager resultManager = null;
    
    private bool m_isTransitioning = false; // 遷移中フラグ
    private Coroutine m_transitionCoroutine = null; // 現在実行中のコルーチン

    /// <summary>
    /// イベント購読を開始
    /// </summary>
    private void OnEnable()
    {
        Debug.Log($"[SceneTransitionManager] OnEnable: SceneFader={sceneFader != null}, LoadSceneCommands={loadSceneCommands?.Length ?? 0}個");
        
        // ロードシーンコマンドのイベントを購読
        if (loadSceneCommands != null)
        {
            foreach (var command in loadSceneCommands)
            {
                if (command != null)
                {
                    command.OnSceneLoadRequested += StartSceneTransition;
                    Debug.Log($"[SceneTransitionManager] LoadSceneCommand '{command.name}' のイベントを購読");
                }
            }
        }
        // プレイヤーゴールとステージ終了のイベントを購読
        PlayerGoal.GoalEvent += StartSceneTransition;
        StageEndManager.NextSceneTransition += StartSceneTransition;
        
        Debug.Log($"[SceneTransitionManager] StageEndManager.NextSceneTransitionイベントを購読しました");
        
        m_isTransitioning = false;
        m_transitionCoroutine = null;
    }

    /// <summary>
    /// イベント購読解除
    /// </summary>
    private void OnDisable()
    {
        if (loadSceneCommands != null)
        {
            foreach (var command in loadSceneCommands)
            {
                if (command != null)
                {
                    command.OnSceneLoadRequested -= StartSceneTransition;
                }
            }
        }
        PlayerGoal.GoalEvent -= StartSceneTransition;
        StageEndManager.NextSceneTransition -= StartSceneTransition;
        
        Debug.Log($"[SceneTransitionManager] イベント購読を解除しました");
        
        // コルーチン停止
        if (m_transitionCoroutine != null)
        {
            StopCoroutine(m_transitionCoroutine);
            m_transitionCoroutine = null;
        }
    }

    /// <summary>
    /// 初期化処理
    /// シーン開始時にフェードイン
    /// </summary>
    void Start()
    {
        if (sceneFader == null)
        {
            Debug.LogError($"[SceneTransitionManager] SceneFaderがアタッチされていません！");
        }
        StartCoroutine(InitialFadeIn());
    }

    /// <summary>
    /// シーン遷移を開始
    /// </summary>
    /// <param name="sceneName">遷移先のシーン名</param>
    private void StartSceneTransition(string sceneName)
    {
        Debug.Log($"[SceneTransitionManager] StartSceneTransition呼び出し: シーン名={sceneName}, 遷移中={m_isTransitioning}");
        
        if (m_isTransitioning)
        {
            Debug.LogWarning($"[SceneTransitionManager] 既に遷移中のためスキップ");
            return;
        }
        
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError($"[SceneTransitionManager] シーン名が空またはnullです！");
            return;
        }
        
        if (m_transitionCoroutine != null)
        {
            StopCoroutine(m_transitionCoroutine);
        }

        if(resultManager != null)
        {
            if (!resultManager.SetScoreDone)
            {
                Debug.Log(resultManager.SetScoreDone);
                return;
            }
        }

        Debug.Log($"[SceneTransitionManager] シーン遷移コルーチンを開始: {sceneName}");
        m_transitionCoroutine = StartCoroutine(TransitionToScene(sceneName));
    }

    /// <summary>
    /// 初期フェードインのコルーチン
    /// </summary>
    private IEnumerator InitialFadeIn()
    {
        if (sceneFader != null)
        {
            yield return StartCoroutine(sceneFader.FadeIn(fadeDuration));
        }
    }

    /// <summary>
    /// シーン遷移のコルーチン
    /// フェードアウトしてから新シーンをロード
    /// </summary>
    /// <param name="sceneName">遷移先のシーン名</param>
    private IEnumerator TransitionToScene(string sceneName)
    {
        m_isTransitioning = true;
        Debug.Log($"[SceneTransitionManager] フェードアウト開始");
        
        if (sceneFader != null)
        {
            yield return StartCoroutine(sceneFader.FadeOut(fadeDuration));
        }
        
        Debug.Log($"[SceneTransitionManager] シーンをロード: {sceneName}");
        SceneManager.LoadScene(sceneName);
        m_transitionCoroutine = null;
    }
}
