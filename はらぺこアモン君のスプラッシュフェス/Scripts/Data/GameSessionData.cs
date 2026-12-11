using UnityEngine;

/// <summary>
/// ゲームセッション中のデータを保持する静的クラス
/// シーン遷移時のスコアなど一時的なデータの受け渡しに使用
/// 
/// 【引継ぎ用説明】
/// CoinCounterがゲーム結果スコアを保存し、
/// ResultSceneがこのデータを読み取る
/// 
/// 【パブリックメソッド】
/// - SaveScore(score): スコアを保存（結果画面遷移前に呼び出す）
/// - ResetScore(): スコアをリセット（ゲーム開始時に呼び出す）
/// 
/// 【使用フロー】
/// MainScene(ゲーム中) → SaveScore() → 
/// ResultScene(結果画面) → FinalScore読み取り
/// </summary>
public static class GameSessionData
{
    private static int s_finalScore = 0;
    
    /// <summary>
    /// 最終スコア（読み取り専用）
    /// </summary>
    public static int FinalScore 
    { 
        get 
        {
            Debug.Log($"[GameSessionData] FinalScore取得: {s_finalScore}");
            return s_finalScore;
        }
        private set 
        {
            s_finalScore = value;
        }
    }
    
    /// <summary>
    /// スコアを保存する
    /// </summary>
    /// <param name="score">保存するスコア値</param>
    public static void SaveScore(int score)
    {
        s_finalScore = score;
        Debug.Log($"[GameSessionData] スコアを保存しました: {s_finalScore}");
    }
    
    /// <summary>
    /// スコアをリセットする（ゲーム開始時に呼ぶ）
    /// </summary>
    public static void ResetScore()
    {
        Debug.Log($"[GameSessionData] スコアをリセット: {s_finalScore} → 0");
        s_finalScore = 0;
    }
}
