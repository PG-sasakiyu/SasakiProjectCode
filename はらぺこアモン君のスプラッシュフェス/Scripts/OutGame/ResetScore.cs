using UnityEngine;

/// <summary>
/// 保存されている全データの初期化処理
/// </summary>
public class ResetScore : MonoBehaviour
{
    /// <summary>
    /// 起動時のデータ削除実行
    /// </summary>
    private void Start()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("ResetScore");
    }
}