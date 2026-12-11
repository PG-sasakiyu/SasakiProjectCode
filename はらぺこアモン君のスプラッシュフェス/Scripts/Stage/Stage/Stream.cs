using UnityEngine;
using System.Collections.Generic;

public class Stream : MonoBehaviour
{
    /// <summary>
    /// ステージ内のオブジェクトを流水で流すクラス
    /// 
    /// 【引継ぎ用説明】
    /// トリガーコライダー内に入ったRigidbodyに一定方向の力を与えます。
    /// 水流のような効果を実現できます。
    /// 
    /// 【セットアップ】
    /// 1. GameObjectにこのスクリプト添付
    /// 2. BoxCollider/CapsuleCollider追加、IsTrigger = true
    /// 3. streamPowerをインスペクタで調整（推奨：5～15）
    /// 4. そのGameObjectの向き（Z軸）が流水方向になります
    /// 
    /// 【パラメータ】
    /// streamPower: 流水の強さ（大きいほど強い力で流される）
    /// 
    /// 【動作】
    /// OnTriggerEnter: Rigidbodyをリストに追加
    /// FixedUpdate: 毎フレーム力を与える
    /// OnTriggerExit: Rigidbodyをリストから削除
    /// </summary>

    [SerializeField]
    private float streamPower = 10f;

    private List<Rigidbody> rigidbodies;

    private void Awake()
    {
        rigidbodies = new List<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null && !rigidbodies.Contains(rb))
        {
            rigidbodies.Add(rb);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null && rigidbodies.Contains(rb))
        {
            rigidbodies.Remove(rb);
        }
    }

    private void FixedUpdate()
    {
        foreach (Rigidbody rb in rigidbodies)
        {
            rb.AddForce(transform.forward * streamPower, ForceMode.Force);
        }
    }
}
