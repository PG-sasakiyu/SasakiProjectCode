using UnityEngine;
using System;

    /// <summary>
    /// ステージ終了を管理するクラス
    /// タイムアップイベントを監視し、次のシーンへの遷移を制御する
    /// </summary>
public class StageEndManager : MonoBehaviour
{
    // 次のシーンへの遷移を通知するイベント
    public static event Action<string> NextSceneTransition;

    [SerializeField]
    private StageData m_stageData = null;

    [SerializeField]
    private float waitTimeAfterTimeUp = 5.0f;
    
    private bool m_hasTransitioned = false;

    /// <summary>
    /// イベント購読を開始
    /// </summary>
    private void OnEnable()
    {
        Debug.Log($"[StageEndManager] OnEnable: StageData = {(m_stageData != null ? m_stageData.name : "NULL")}");
        
        // TimeUpイベントを購読
        InGameTimer.TimeUp += OnTimeUp;
        m_hasTransitioned = false;
        
        Debug.Log($"[StageEndManager] TimeUpイベントを購読しました");
    }

    /// <summary>
    /// イベント購読を解除
    /// </summary>
    private void OnDisable()
    {
        // 購読解除
        InGameTimer.TimeUp -= OnTimeUp;
        Debug.Log($"[StageEndManager] TimeUpイベントの購読を解除しました");
    }

    /// <summary>
    /// タイムアップ時の処理
    /// </summary>
    /// <param name="isTimeUp">タイムアップしたかどうか</param>
    private void OnTimeUp(bool isTimeUp)
    {
        Debug.Log($"[StageEndManager] OnTimeUp呼び出し: isTimeUp={isTimeUp}, hasTransitioned={m_hasTransitioned}");
        
        if (!isTimeUp || m_hasTransitioned) 
        {
            Debug.LogWarning($"[StageEndManager] 遷移をスキップ: isTimeUp={isTimeUp}, hasTransitioned={m_hasTransitioned}");
            return;
        }
        
        m_hasTransitioned = true;
        
        // スコアを保存
        if (CoinCounter.Instance != null)
        {
            int score = CoinCounter.Instance.TotalScore;
            GameSessionData.SaveScore(score);
            Debug.Log($"[StageEndManager] スコアを保存: {score}");
        }
        else
        {
            Debug.LogWarning($"[StageEndManager] CoinCounter.Instanceがnullです");
        }
        
        // 次のシーン名を確認
        string nextSceneName = m_stageData != null ? m_stageData.NextSceneName : "NULL";
        Debug.Log($"[StageEndManager] NextSceneTransitionイベントを発火: シーン名={nextSceneName}, リスナー数={NextSceneTransition?.GetInvocationList().Length ?? 0}");
        
        // タイムアップ後、最終スコアをシーン移動
        NextSceneTransition?.Invoke(nextSceneName);
        
        if (NextSceneTransition == null)
        {
            Debug.LogError($"[StageEndManager] NextSceneTransitionイベントにリスナーが登録されていません！");
        }
    }
}
