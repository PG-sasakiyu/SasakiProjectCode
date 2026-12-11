using UnityEngine;

/// <summary>
/// 敵の基本的な移動機能を提供するクラス
/// 目標に向かう移動、方向指定移動、停止、向きの制御を実装
///
/// 【引継ぎ用説明】
/// EnergyFish、EnemyMove、その他の敵キャラクターの
/// 低レベル移動処理を提供する基本クラス
/// 
/// 【主なメソッド】
/// - MoveTowards(position): 指定位置に向かって移動
/// - MoveInDirection(direction): 指定方向に移動
/// - StopMovement(): 移動を完全に停止
/// - HasReachedTarget(position): 目標到達判定
/// 
/// 【パラメータ】
/// - m_moveSpeed: 移動速度（デフォルト：1f）
/// - m_rigidbody: 物理演算用Rigidbody参照
/// 
/// 【実装のポイント】
/// Translate()で移動し、ApplyFacing()で移動方向に向きを変更
/// 目標到達時はTransform直接操作で位置を合わせる
/// </summary>
public class EnemyMove : MonoBehaviour
{
    [SerializeField]
    private float m_moveSpeed = 1f; // 移動速度
    [SerializeField]
    private Rigidbody m_rigidbody; // Rigidbodyへの参照

    /// <summary>
    /// 移動速度のプロパティ
    /// </summary>
    public float MoveSpeed
    {
        get { return m_moveSpeed; }
        set { m_moveSpeed = value; }
    }

    /// <summary>
    /// 指定した位置に向かって移動
    /// </summary>
    /// <param name="targetPosition">目標位置</param>
    public void MoveTowards(Vector3 targetPosition)
    {
        var direction = targetPosition - transform.position;
        float distance = direction.magnitude;
        
        // 目標まで十分離れている場合は移動
        if (distance > m_moveSpeed * Time.deltaTime)
        {
            transform.Translate(direction.normalized * m_moveSpeed * Time.deltaTime, Space.World);
        }
        else
        {
            // 目標に到達した場合は位置を合わせる
            transform.position = targetPosition;
        }
        
        // 移動方向に向きを合わせる
        ApplyFacing(direction);
    }

    /// <summary>
    /// 指定した方向に移動
    /// </summary>
    /// <param name="direction">移動方向</param>
    public void MoveInDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0)
        {
            transform.Translate(direction.normalized * m_moveSpeed * Time.deltaTime, Space.World);
            ApplyFacing(direction);
        }
    }

    /// <summary>
    /// 移動を停止
    /// Rigidbodyの速度をゼロにする
    /// </summary>
    public void StopMovement()
    {
        if (m_rigidbody != null)
        {
            m_rigidbody.linearVelocity = Vector3.zero;
            m_rigidbody.angularVelocity = Vector3.zero;
        }
    }

    /// <summary>
    /// 目標に到達したか判定
    /// </summary>
    /// <param name="targetPosition">目標位置</param>
    /// <returns>到達していればtrue</returns>
    public bool HasReachedTarget(Vector3 targetPosition)
    {
        var direction = targetPosition - transform.position;
        return direction.magnitude <= m_moveSpeed * Time.deltaTime;
    }

    /// <summary>
    /// 危険な位置から逃げる方向を取得
    /// </summary>
    /// <param name="dangerPosition">危険な位置（プレイヤーなど）</param>
    /// <returns>逃げる方向のベクトル</returns>
    public Vector3 GetEscapeDirection(Vector3 dangerPosition)
    {
        var myPos = transform.position;
        var escapeVector = myPos - dangerPosition;
        escapeVector.z = 0f;

        // ベクトルが0に近い場合はデフォルト方向を返す
        if (escapeVector.sqrMagnitude <= 1e-6f)
        {
            escapeVector = Vector3.right;
        }

        return escapeVector.normalized;
    }

    /// <summary>
    /// 移動方向に向きを合わせる
    /// </summary>
    /// <param name="moveDirection">移動方向</param>
    private void ApplyFacing(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude <= 1e-6f)
            return;

        // Y軸を除いた水平方向のベクトルを計算
        Vector3 horizontal = new Vector3(moveDirection.x, 0f, moveDirection.z);
        if (horizontal.sqrMagnitude <= 1e-6f)
        {
            // 水平成分がない場合は現在の前方向を使用
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude <= 1e-6f)
            {
                horizontal = Vector3.forward;
            }
            else
            {
                horizontal = forward.normalized;
            }
        }
        else
        {
            horizontal.Normalize();
        }

        // 計算した方向に向きを設定
        transform.rotation = Quaternion.LookRotation(horizontal, Vector3.up);
    }
}
