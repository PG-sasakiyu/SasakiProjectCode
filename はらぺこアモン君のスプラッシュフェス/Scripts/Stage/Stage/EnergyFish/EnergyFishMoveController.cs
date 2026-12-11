using UnityEngine;

/// <summary>
/// エネルギーフィッシュの移動ロジックを管理するクラス
/// 
/// 【引継ぎ用説明】
/// EnemyMove（低レベルの移動）を使用して、
/// 高レベルの移動パターン（往復、ループ、逃走など）を実装
/// 
/// 【パターン別処理】
/// - MoveBackAndForceTrip(): 指定点を往復
/// - MoveLoopedTrip(): 指定点をループ
/// - MoveToReturnPosition(): 元の位置に帰還
/// - MoveForcedDirection(): 強制方向に移動
/// - MoveEscape(): プレイヤーから逃走
/// 
/// 【使用箇所】
/// EnergyFishMove.Update() で各移動メソッドを呼び出す
/// </summary>
public class EnergyFishMoveController
{
    private readonly EnemyMove m_enemyMove;
    private readonly Vector3[] m_changeDirectionPoints;
    
    private int m_currentTargetPointIndex;
    private bool m_isMovingReturn;
    private Vector3 m_returnPos;
    private Vector2 m_forcedMoveDirection;
    private float m_forceMoveEndTime;
    private InGameTimer m_inGameTimer;

    public EnergyFishMoveController(EnemyMove enemyMove, Vector3[] changeDirectionPoints)
    {
        m_enemyMove = enemyMove;
        m_changeDirectionPoints = changeDirectionPoints;
    }

    /// <summary>
    /// タイマー参照を設定
    /// </summary>
    public void SetInGameTimer(InGameTimer timer)
    {
        m_inGameTimer = timer;
    }

    /// <summary>
    /// 復帰位置を設定
    /// </summary>
    public void SetReturnPosition(Vector3 position)
    {
        m_returnPos = position;
    }

    /// <summary>
    /// 往復移動処理
    /// </summary>
    public void MoveBackAndForceTrip()
    {
        if (m_enemyMove == null || m_changeDirectionPoints == null || m_changeDirectionPoints.Length == 0) 
            return;

        if (!m_isMovingReturn)
        {
            m_enemyMove.MoveTowards(m_changeDirectionPoints[m_currentTargetPointIndex]);
            if (m_enemyMove.HasReachedTarget(m_changeDirectionPoints[m_currentTargetPointIndex]))
            {
                m_currentTargetPointIndex++;
                if (m_currentTargetPointIndex >= m_changeDirectionPoints.Length)
                {
                    m_currentTargetPointIndex = m_changeDirectionPoints.Length - 1;
                    m_isMovingReturn = true;
                }
            }
        }
        else
        {
            m_enemyMove.MoveTowards(m_changeDirectionPoints[m_currentTargetPointIndex]);
            if (m_enemyMove.HasReachedTarget(m_changeDirectionPoints[m_currentTargetPointIndex]))
            {
                m_currentTargetPointIndex--;
                if (m_currentTargetPointIndex < 0)
                {
                    m_currentTargetPointIndex = 1;
                    m_isMovingReturn = false;
                }
            }
        }
    }

    /// <summary>
    /// ループ移動処理
    /// </summary>
    public void MoveLoopedTrip()
    {
        if (m_enemyMove == null || m_changeDirectionPoints == null || m_changeDirectionPoints.Length == 0) 
            return;

        m_enemyMove.MoveTowards(m_changeDirectionPoints[m_currentTargetPointIndex]);
        if (m_enemyMove.HasReachedTarget(m_changeDirectionPoints[m_currentTargetPointIndex]))
        {
            m_currentTargetPointIndex++;
            if (m_currentTargetPointIndex >= m_changeDirectionPoints.Length)
            {
                m_currentTargetPointIndex = 0;
            }
        }
    }

    /// <summary>
    /// 逃走移動処理
    /// </summary>
    public void MoveEscape(Vector3 playerPosition)
    {
        if (m_enemyMove == null) return;

        var escapeDirection = m_enemyMove.GetEscapeDirection(playerPosition);
        m_enemyMove.MoveInDirection(escapeDirection);
    }

    /// <summary>
    /// 元の位置に戻る移動処理
    /// </summary>
    public bool MoveBack()
    {
        if (m_enemyMove == null) return false;

        m_enemyMove.MoveTowards(m_returnPos);
        return m_enemyMove.HasReachedTarget(m_returnPos);
    }

    /// <summary>
    /// 強制移動処理
    /// </summary>
    public bool MoveForcedMove()
    {
        if (m_enemyMove == null) return false;

        float currentTime = m_inGameTimer != null ? m_inGameTimer.ElapsedTime : Time.time;
        bool shouldContinue = m_forceMoveEndTime > currentTime;

        if (shouldContinue)
        {
            Vector3 moveDir3D = new Vector3(m_forcedMoveDirection.x, m_forcedMoveDirection.y, 0);
            m_enemyMove.MoveInDirection(moveDir3D);
            return true;
        }
        else
        {
            m_enemyMove.StopMovement();
            return false;
        }
    }

    /// <summary>
    /// 強制移動を設定
    /// </summary>
    public void SetForcedMove(Vector2 direction, float duration)
    {
        m_forcedMoveDirection = direction.normalized;
        float currentTime = m_inGameTimer != null ? m_inGameTimer.ElapsedTime : Time.time;
        m_forceMoveEndTime = currentTime + duration;
    }

    /// <summary>
    /// 移動を停止
    /// </summary>
    public void StopMovement()
    {
        if (m_enemyMove != null)
        {
            m_enemyMove.StopMovement();
        }
    }

    /// <summary>
    /// リセット
    /// </summary>
    public void Reset()
    {
        m_currentTargetPointIndex = 0;
        m_isMovingReturn = false;
    }
}
