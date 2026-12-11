using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// リザルトシーンでスコアを表示するクラス
/// </summary>
public class ResultScoreDisplay : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI scoreText; // Unity UI の Text コンポーネント
    
    // TextMeshPro を使用する場合はこちらをコメント解除
    // [SerializeField]
    // private TMPro.TextMeshProUGUI scoreText;
    
    private void Start()
    {
        Debug.Log($"[ResultScoreDisplay] Start: リザルトシーン開始");
        DisplayScore();
    }
    
    private void OnEnable()
    {
        Debug.Log($"[ResultScoreDisplay] OnEnable: スコア表示準備");
    }
    
    /// <summary>
    /// スコアを表示
    /// </summary>
    private void DisplayScore()
    {
        int score = GameSessionData.FinalScore;
        Debug.Log($"[ResultScoreDisplay] 取得したスコア: {score}");
        
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
            Debug.Log($"[ResultScoreDisplay] スコアをUIに表示しました: {score}");
        }
        else
        {
            Debug.LogError($"[ResultScoreDisplay] scoreText が null です。Inspector でアタッチしてください。");
        }
    }
}
