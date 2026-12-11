using UnityEngine;

/// <summary>
/// プールされたオブジェクトの動作を制御するインターフェース
/// 
/// 【引継ぎ用説明】
/// ObjectPoolを使用するオブジェクトが実装すべきインターフェースです。
/// プール取得時と返却時の初期化・クリーンアップ処理を定義します。
/// 
/// 【実装例】
/// public class MyPooledObject : MonoBehaviour, IPoolable
/// {
///     public void OnSpawnFromPool()
///     {
///         // プール取得時の初期化
///         gameObject.SetActive(true);
///     }
///     
///     public void OnReturnToPool()
///     {
///         // プール返却時のクリーンアップ
///         gameObject.SetActive(false);
///         // 他の状態もリセット（コライダー無効化など）
///     }
/// }
/// 
/// 【使用時の注意】
/// - OnSpawnFromPool()でgameObject.SetActive(true)を呼ぶ
/// - OnReturnToPool()でリソースの完全なクリーンアップを行う
/// - コールバック内でnullチェックを忘れずに
/// </summary>
public interface IPoolable
{
    /// <summary>
    /// プールから取得された時に呼ばれる
    /// オブジェクトの有効化と初期化処理をここで行う
    /// </summary>
    void OnSpawnFromPool();

    /// <summary>
    /// プールに返却される時に呼ばれる
    /// オブジェクトのリセットと無効化処理をここで行う
    /// </summary>
    void OnReturnToPool();
}
