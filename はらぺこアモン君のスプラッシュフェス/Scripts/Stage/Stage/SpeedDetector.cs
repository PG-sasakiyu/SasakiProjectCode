using JetBrains.Annotations;
using UnityEngine;

/// <summary>
/// プレイヤーの速度と状態を検出するクラス
/// トリガー領域に入ったプレイヤーの物理データを記録
/// 
/// 【引継ぎ用説明】
/// 壁破壊時に必要なプレイヤーの物理情報（速度、角速度、チャージ状態）を
/// 記録して保持します。
/// 
/// 【使用方法】
/// SpeedDetectorはBreakWallで使用され、
/// OnTriggerEnterでプレイヤーが衝突した時に物理データを記録します。
/// 
/// 【記録される情報】
/// - PlayerSpeed: プレイヤーの速度大きさ（magnitude）
/// - PlayerLinearVelocity: プレイヤーの速度ベクトル
/// - PlayerAngularVelocity: プレイヤーの回転速度
/// - IsPlayerChargeMoving: チャージ移動中かどうか
/// 
/// 【実装のポイント】
/// ResetDetector()でプレイヤー非接触時に値を初期化
/// BreakWallでOnWallDestroyedイベント発火時に
/// この値が使用されます
/// </summary>
public class SpeedDetector : MonoBehaviour
{
    [SerializeField]
    private Collider m_wallCollider;
    // �v���C���[�̑��x
    private float playerSpeed;
    // プレイヤーの線形速度
    private Vector3 playerLinearVelocity;
    // プレイヤーの角速度
    private Vector3 playerAngularVelocity;
    // プレイヤーがチャージ移動中かどうか
    private bool isPlayerChargeMoving;

    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Start()
    {
       ResetDetector();
    }

    /// <summary>
    /// トリガー進入時の処理
    /// プレイヤーの物理データを記録
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            var playerRigidbody = other.attachedRigidbody;
            if (playerRigidbody != null)
            {
                // 速度と回転速度を記録
                playerSpeed = playerRigidbody.linearVelocity.magnitude;
                playerLinearVelocity = playerRigidbody.linearVelocity;
                playerAngularVelocity = playerRigidbody.angularVelocity;
                // チャージ移動状態を記録
                isPlayerChargeMoving = other.gameObject.GetComponent<PlayerState>().IsChargeMoving;

                if (isPlayerChargeMoving)
                {
                    m_wallCollider.isTrigger = true;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            m_wallCollider.isTrigger = false;
        }
    }

    // �ȉ��A�e�v���p�e�B�̃Q�b�^�[
    public float PlayerSpeed => playerSpeed;
    public Vector3 PlayerLinearVelocity => playerLinearVelocity;
    public Vector3 PlayerAngularVelocity => playerAngularVelocity;
    public bool IsPlayerChargeMoving => isPlayerChargeMoving;

    /// <summary>
    /// 検出器をリセット
    /// 全ての記録値を初期化
    /// </summary>
    public void ResetDetector()
    {
        playerSpeed = 0f;
        playerLinearVelocity = Vector3.zero;
        playerAngularVelocity = Vector3.zero;
        isPlayerChargeMoving = false;
    }
}
