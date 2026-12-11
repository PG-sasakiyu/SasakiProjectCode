using UnityEngine;
using System.Collections;

/// <summary>
/// ヒットストップと画面揺れを制御するクラス
/// 壁破壊イベントを受けてエフェクトを実行
/// </summary>
public class HitStopController : MonoBehaviour
{
    [SerializeField]
    private HitStopSetting hitStopSetting; // ヒットストップ設定

    /// <summary>
    /// イベント購読を開始
    /// </summary>
    private void OnEnable()
    {
        BreakWall.OnWallDestroyed += HandleWallDestroyed;
    }

    /// <summary>
    /// イベント購読を解除
    /// </summary>
    private void OnDisable()
    {
        BreakWall.OnWallDestroyed -= HandleWallDestroyed;
    }

    /// <summary>
    /// 壁破壊時の処理
    /// ヒットストップと画面揺れを実行
    /// </summary>
    /// <param name="wallPos">壁の位置</param>
    /// <param name="playerPos">プレイヤーの位置</param>
    /// <param name="scale">壁のスケール</param>
    /// <param name="fishNum">生成する魚の数</param>
    private void HandleWallDestroyed(Vector3 wallPos, Vector3 playerPos, Vector3 scale, int fishNum)
    {
        if (hitStopSetting != null)
        {
            StartCoroutine(HitStopAndShake());
        }
    }

    /// <summary>
    /// ヒットストップと画面揺れのコルーチン
    /// </summary>
    private IEnumerator HitStopAndShake()
    {
        // 時間を停止（ヒットストップ）
        Time.timeScale = 0f;

        // 実時間でヒットストップの継続時間を待機
        yield return new WaitForSecondsRealtime(hitStopSetting.HitStopDuration);
        
        // 時間を再開
        Time.timeScale = 1f;

        // カメラシェイクを実行
        if (CameraShaker.Instance != null)
        {
            CameraShaker.Instance.Shake(
                hitStopSetting.CameraShakeDuration,
                hitStopSetting.CameraShakeMagnitude,
                hitStopSetting.CameraShakeFrequency,
                hitStopSetting.UseSmoothShake
            );
        }
    }
}