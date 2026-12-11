using UnityEngine;

/// <summary>
/// ヒットストップと画面揺れの設定を管理するScriptableObject
/// 壁破壊時のエフェクト設定を一元管理
/// </summary>
[CreateAssetMenu(fileName = "HitStopSetting", menuName = "GimmickSetting/HitStopSetting", order = 2)]
public class HitStopSetting : ScriptableObject
{
    [Header("ヒットストップ設定")]
    [SerializeField]
    [Tooltip("ヒットストップの継続時間（秒）")]
    private float hitStopDuration = 0.1f;

    [Header("画面揺れ設定")]
    [SerializeField]
    [Tooltip("画面揺れの継続時間（秒）")]
    private float cameraShakeDuration = 0.15f;

    [SerializeField]
    [Tooltip("画面揺れの大きさ")]
    private float cameraShakeMagnitude = 0.3f;

    [SerializeField]
    [Tooltip("画面揺れの周波数")]
    private float cameraShakeFrequency = 15f;

    [SerializeField]
    [Tooltip("揺れのタイプ（true: Perlinノイズ、false: ランダム）")]
    private bool useSmoothShake = true;

    // 以下、各プロパティのゲッター
    public float HitStopDuration => hitStopDuration;
    public float CameraShakeDuration => cameraShakeDuration;
    public float CameraShakeMagnitude => cameraShakeMagnitude;
    public float CameraShakeFrequency => cameraShakeFrequency;
    public bool UseSmoothShake => useSmoothShake;
}
