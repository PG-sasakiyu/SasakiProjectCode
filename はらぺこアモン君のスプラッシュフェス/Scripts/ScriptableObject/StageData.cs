using UnityEngine;

/// <summary>
/// ステージごとの設定データを管理するScriptableObject
/// 水の抵抗力、制限時間、次のシーン名などを設定
/// </summary>
[CreateAssetMenu(fileName = "StageData", menuName = "ScriptableObjects/StageData", order = 4)]
public class StageData : ScriptableObject
{
    [SerializeField]
    private float waterResistance = 0.5f; // 水の抵抗力（速度減衰率）
    [SerializeField]
    private string nextSceneName = null; // 次に遷移するシーン名

    [SerializeField]
    private float timeLimit = 300f; // 制限時間（秒）

    // 以下、各プロパティのゲッター
    public float WaterResistance => waterResistance;
    public string NextSceneName => nextSceneName;

    public float TimeLimit => timeLimit;
}
