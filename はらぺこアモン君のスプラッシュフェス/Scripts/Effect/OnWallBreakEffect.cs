using UnityEngine;

/// <summary>
/// 壁破壊時のエフェクトを制御するクラス
/// 壁が破壊されたイベントを受けてエフェクトを生成
/// 
/// 【引継ぎ用説明】
/// BreakWall.OnWallDestroyedイベントを購読し、
/// 壁破壊位置にエフェクトを生成・音声再生
/// 
/// 【パラメータ】
/// - wallbreakEffect: 壁破壊エフェクトのプレハブ
/// - effectCorrectionRate: エフェクトサイズの補正倍率
/// - effectLifetime: エフェクトの持続時間
/// </summary>
public class OnWallBreakEffect : MonoBehaviour
{
    [SerializeField]
    private float effectCorrectionRate = 1.0f; // エフェクトサイズの補正率

    [SerializeField]
    private GameObject wallbreakEffect; // 壁破壊エフェクトのプレハブ

    [SerializeField]
    private float effectLifetime = 5.0f; // エフェクトの持続時間（秒）

    /// <summary>
    /// イベント購読を開始
    /// </summary>
    private void OnEnable()
    {
        BreakWall.OnWallDestroyed += WallBreakEffect;
    }

    /// <summary>
    /// イベント購読を解除
    /// </summary>
    private void OnDisable()
    {
        BreakWall.OnWallDestroyed -= WallBreakEffect;
    }

    /// <summary>
    /// 壁破壊エフェクトを生成
    /// </summary>
    /// <param name="wallPos">壁の位置</param>
    /// <param name="playerPos">プレイヤーの位置</param>
    /// <param name="wallScale">壁のスケール</param>
    /// <param name="fishNum">生成する魚の数</param>
    private void WallBreakEffect(Vector3 wallPos, Vector3 playerPos, Vector3 wallScale, int fishNum) 
    {
        if (wallbreakEffect != null)
        {
            // 壁破壊音を再生
            SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.WallBreak);
            
            // エフェクトを生成
            GameObject effect = Instantiate(wallbreakEffect, wallPos, Quaternion.identity);
            // 壁のスケールに応じてエフェクトのサイズを調整
            effect.transform.localScale = wallScale * effectCorrectionRate;
            
            // 指定時間後にエフェクトを削除
            Destroy(effect, effectLifetime);
        }
    }
}
