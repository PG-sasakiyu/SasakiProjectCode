using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Startの処理順を明示化するためのSchedulerクラス
/// IStartTaskを実装したコンポーネントを自動検出し、StartOrderが小さい順に初期化処理を実行
/// 
/// 【引継ぎ用説明】
/// ゲーム開始時にシーン内のすべてのIStartTask実装コンポーネントを検出し、
/// StartOrder値でソートして順序付き初期化を実行します。
/// 
/// 【実行フロー】
/// 1. FindObjectsByType<MonoBehaviour>()でシーン内の全MonoBehaviourを取得
/// 2. IStartTask実装コンポーネントのみをフィルタ
/// 3. StartOrderでソート（小さい順）
/// 4. PlayerGenerater → 他のコンポーネント の順で OnStartTask()呼び出し
/// 
/// 【重要】
/// - PlayerGeneraterは必須で、最初に実行される
/// - PlayerGenerater実行後にPlayerオブジェクトを検索して取得
/// - その他のコンポーネントには取得したPlayerオブジェクトを渡す
/// 
/// 【使用例（実装側）】
/// public class MySystem : MonoBehaviour, IStartTask
/// {
///     public int StartOrder => 5;  // 5番目に実行
///     public void OnStartTask(GameObject player) { /* 初期化処理 */ }
/// }
/// </summary>
public class StartScheduler : MonoBehaviour
{
    /// <summary>
    /// 初期化処理
    /// 各コンポーネントを決められた順序で初期化
    /// </summary>
    void Start()
    {
        // シーン内のIStartTask実装コンポーネントを全取得し、StartOrderでソート
        var allStartTasks = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<IStartTask>()
            .OrderBy(t => t.StartOrder)
            .ToList();

        // PlayerGeneraterが見つからない場合
        if (!allStartTasks.OfType<PlayerGenerater>().Any())
        {
            //Debug.LogError("PlayerGeneraterがシーン内に見つかりません。PlayerGeneraterがアタッチされているかどうか確認してください。");
            //return;
        }

        // 各タスクを実行
        GameObject playerObj = null;
        foreach (var task in allStartTasks)
        {
            var component = task as MonoBehaviour;
            if (component == null) continue;

            // PlayerGenerater実行直後にPlayerオブジェクトを取得
            if (task is PlayerGenerater)
            {
                task.OnStartTask(playerObj);
                playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj == null)
                {
                    Debug.LogError("Playerオブジェクトが見つかりません。PlayerGeneratorがアタッチされているかどうかと、プレイヤーのオブジェクトのタグを確認してください。");
                }
            }
            else
            {
                // その他のコンポーネントにはPlayerオブジェクトを渡す
                task.OnStartTask(playerObj);
            }
        }
    }
}
