using System;
using UnityEngine;

/// <summary>
/// 逃げるかどうかを決める時にプレイヤーを検出するコンポーネント
/// トリガー領域内のプレイヤーを追跡
/// 
/// 【引継ぎ用説明】
/// EnergyFishが逃走（Escape）モードになるかどうかを判定するために使用
/// SphereCollider（IsTrigger=true）内にプレイヤーが存在するかチェック
/// 
/// 【パブリックメンバー】
/// - IsDetectedPlayer: プレイヤーが範囲内にいるかどうか
/// - Player: 検出されたプレイヤーのGameObject
/// 
/// 【使用箇所】
/// EnergyFishMove.UpdateMoveMode() で IsDetectedPlayer をチェック
/// </summary>
public class PlayerDetector : MonoBehaviour
{
   // プレイヤーが検出されているかどうか
   private bool isdetectedPlayer = false;
   // 検出されたプレイヤーのGameObject
   private GameObject player;

    // プレイヤー検出状態のゲッター
    public bool IsDetectedPlayer { get { return isdetectedPlayer; } }
    // プレイヤーGameObjectのゲッター
    public GameObject Player { get { return player; } }

    /// <summary>
    /// トリガー進入時の処理
    /// プレイヤーを検出して記録
    /// </summary>
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
          player = collision.gameObject;
            isdetectedPlayer = true;
        }
    }

    /// <summary>
    /// トリガー内に留まっている間の処理
    /// プレイヤーの参照を更新し続ける
    /// </summary>
    private void OnTriggerStay(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            player = collision.gameObject;
            isdetectedPlayer = true;
        }
    }

    /// <summary>
    /// トリガー退出時の処理
    /// プレイヤー検出をリセット
    /// </summary>
    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
           isdetectedPlayer = false;
        }
    }
}
