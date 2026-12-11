using UnityEngine;
using System;
using System.Runtime.CompilerServices;

/// <summary>
/// ゲーム内の経過時間を管理するクラス
/// タイムリミットに達したら、時間切れ時にイベントを発行
/// 
/// 【引継ぎ用説明】
/// ゲーム開始からの経過時間をカウント
/// StageDataで指定されたTimeLimit（制限時間）に到達したら
/// TimeUpイベントを発火（bool値：true=時間切れ）
/// 
/// 【使用方法】
/// InGameTimer.TimeUp += (isTimeUp) => { /* 処理 */ };
/// 
/// 【パラメータ】
/// - m_stageData.TimeLimit: 制限時間（秒）
/// - m_elapsedTime: 経過時間
/// 
/// 【依存関係】
/// ComboCheck、InGameOther各種で参照されます
/// </summary>
public class InGameTimer : MonoBehaviour
{
    /// <summary>
    /// ゲーム内の経過時間を管理するクラス
    /// タイムリミットに達したら、時間切れ時にイベントを発行
    /// </summary>

    // タイムアップイベント（trueで時間切れ通知）
    public static event Action<bool> TimeUp;

    [SerializeField]
    private StageData m_stageData = null; // ステージデータ

    [SerializeField]
    private TimerUIManager m_timerUIManager = null;

    // �o�ߎ��ԁi�b�j
    private float m_elapsedTime = 0f;
    
    // タイムアップイベントを発行したかどうかのフラグ
    private bool m_hasTimeUpFired = false;

    private bool m_isStart = false;

    private void OnEnable()
    {
        m_elapsedTime = 0f;
        m_hasTimeUpFired = false;
    }

    private void Start()
    {
        if (m_stageData == null)
        {
            Debug.LogError($"[InGameTimer {GetInstanceID()}] StageData is NULL!");
        }
    }

    /// <summary>
    /// 毎フレーム経過時間を更新
    /// タイムリミットに達したらイベントを発火
    /// </summary>
    private void Update()
    {
        if (m_stageData == null) return;

        if (!m_timerUIManager.IsStart)
        {
            return;
        }
        
        m_elapsedTime += Time.deltaTime;
        
        // タイムリミットに達した場合、まだイベントを発行していない場合
        if (m_elapsedTime >= m_stageData.TimeLimit && !m_hasTimeUpFired)
        {
           Debug.Log($"[InGameTimer] タイムアップ！経過時間: {m_elapsedTime}秒 / リミット: {m_stageData.TimeLimit}秒, リスナー数: {TimeUp?.GetInvocationList().Length ?? 0}");
           TimeUp?.Invoke(true);
           m_hasTimeUpFired = true;
           
           if (TimeUp == null)
           {
               Debug.LogError($"[InGameTimer] TimeUpイベントにリスナーが登録されていません！");
           }
        }
    }

    /// <summary>
    /// 経過時間
    /// </summary>
    public float ElapsedTime => m_elapsedTime;
}
