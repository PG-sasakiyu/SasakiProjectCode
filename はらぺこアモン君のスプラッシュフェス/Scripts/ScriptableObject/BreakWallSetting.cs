using UnityEngine;

/// <summary>
/// 壊れる壁の設定を管理するScriptableObject
/// 耐久値、破片の挙動、テクスチャなどを設定
/// </summary>
[CreateAssetMenu(fileName = "BreakWallSetting", menuName = "GimmickSetting/BreakWallSetting", order = 1)]
public class BreakWallSetting : ScriptableObject
{
    [SerializeField]
    private int durability = 1; // 壁の耐久値

    [SerializeField]
    private float flagmentVelocityIncreaseRate = 2.0f; // 破片の速度増加率

    [SerializeField]
    private float maxEffectDistance = 10.0f; // 距離減衰の最大範囲

    [SerializeField]
    private float playerVelocityDecreaseRateOnBreak = 0.5f; // 壁破壊時のプレイヤー速度減少率

    [SerializeField]
    private float startFadeTime = 5.0f; // フェード開始までの時間（秒）

    [SerializeField]
    private float fadeDuration = 0.01f; // フェードの継続時間（秒）

    [SerializeField]
    private int energyFishNum = 5; // 生成するエネルギーフィッシュの数

    [SerializeField]
    private TextureSetting breakWallTextureSetting = null; // 壁のテクスチャ設定

    // 以下、各プロパティのゲッター
    public int Durability => durability;
    public float FlagmentVelocityIncreaseRate => flagmentVelocityIncreaseRate;
    public float MaxEffectDistance => maxEffectDistance;
    public float PlayerVelocityDecreaseRateOnBreak => playerVelocityDecreaseRateOnBreak;
    public float StartFadeTime => startFadeTime;
    public float FadeDuration => fadeDuration;
    public int EnergyFishNum => energyFishNum;
    public TextureSetting BreakWallTextureSetting => breakWallTextureSetting;
}
