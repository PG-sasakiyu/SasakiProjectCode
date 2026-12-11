using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// シーンのセットアップを確認するデバッグツール
/// </summary>
public class SceneDebugChecker : MonoBehaviour
{
    [SerializeField]
    private bool checkOnStart = true;
    
    private void Start()
    {
        if (checkOnStart)
        {
            CheckCurrentScene();
        }
    }
    
    [ContextMenu("現在のシーンをチェック")]
    public void CheckCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        Debug.Log($"========== シーンチェック: {sceneName} ==========");
        
        // ResultScoreDisplay の確認
        ResultScoreDisplay[] resultDisplays = FindObjectsOfType<ResultScoreDisplay>();
        Debug.Log($"[SceneDebugChecker] ResultScoreDisplay の数: {resultDisplays.Length}");
        foreach (var display in resultDisplays)
        {
            Debug.Log($"  - {display.gameObject.name}");
        }
        
        // CoinCounter の確認（リザルトシーンには無いべき）
        CoinCounter[] coinCounters = FindObjectsOfType<CoinCounter>();
        if (coinCounters.Length > 0)
        {
            Debug.LogWarning($"[SceneDebugChecker] ?? CoinCounter が {coinCounters.Length} 個見つかりました（リザルトシーンには不要）");
            foreach (var counter in coinCounters)
            {
                Debug.LogWarning($"  - {counter.gameObject.name}");
            }
        }
        else
        {
            Debug.Log($"[SceneDebugChecker] ? CoinCounter なし（OK）");
        }
        
        // SceneTransitionManager の確認
        SceneTransitionManager[] transitionManagers = FindObjectsOfType<SceneTransitionManager>();
        Debug.Log($"[SceneDebugChecker] SceneTransitionManager の数: {transitionManagers.Length}");
        
        // InGameTimer の確認
        InGameTimer[] timers = FindObjectsOfType<InGameTimer>();
        Debug.Log($"[SceneDebugChecker] InGameTimer の数: {timers.Length}");
        
        // StageEndManager の確認
        StageEndManager[] stageEndManagers = FindObjectsOfType<StageEndManager>();
        Debug.Log($"[SceneDebugChecker] StageEndManager の数: {stageEndManagers.Length}");
        
        Debug.Log($"========================================");
    }
}
