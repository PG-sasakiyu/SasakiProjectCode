using UnityEngine;

/// <summary>
/// Start 時に実行される順序付タスクのインターフェイス
/// 小さい値ほど先に実行される
/// 
/// 【引継ぎ用説明】
/// このインターフェースは、ゲーム開始時に実行する初期化処理を
/// 優先度順に実行するための仕組みです。
/// 
/// 【使用例】
/// 複数の初期化処理がある場合、StartOrder値で優先度を制御できます。
/// - StartOrder = 0: 最初に実行
/// - StartOrder = 1: その次に実行
/// - StartOrder = 10: 最後に実行（値が大きいほど後実行）
/// </summary>
public interface IStartTask
{
    /// <summary>
    /// タスク実行の優先度を取得
    /// 小さい値ほど先に実行される
    /// </summary>
    int StartOrder { get; }
    
    /// <summary>
    /// ゲーム開始時に実行するタスク処理
    /// </summary>
    /// <param name="context">実行コンテキスト（ゲームマネージャーなど）</param>
    void OnStartTask(GameObject context);
}
