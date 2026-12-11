using UnityEngine;

/// <summary>
/// プレイヤーをワープさせるクラス
/// 
/// 【引継ぎ用説明】
/// ステージ上のワープゾーン（TriggerCollider）にプレイヤーが入ると、
/// 指定した位置にプレイヤーを移動させます。
/// 
/// 【セットアップ方法】
/// 1. GameObject作成（名前：例「WarpZone」）
/// 2. BoxCollider追加、IsTrigger = true
/// 3. このスクリプト添付
/// 4. warpPositionをインスペクタで設定
/// 
/// 【重要}}

/// プレイヤーGameObjectに"Player"タグを設定することが必須です
/// </summary>
public class PlayerWarp : MonoBehaviour
{
    [SerializeField]
    /// <summary>
    /// ワープ先の位置（ワールド座標）
    /// </summary>
    private Vector3 warpPosition;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //プレイヤーを指定した位置にワープさせる
            other.transform.position = warpPosition;
        }
    }
}
