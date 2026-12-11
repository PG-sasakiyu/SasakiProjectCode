
using RayFire;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 壁の破壊を管理するクラス
/// 
/// 【引継ぎ用説明】
/// プレイヤーとの衝突で壁の耐久値を減らし、
/// 耐久値が0になると壁を破壊します。
/// 
/// 【処理フロー】
/// 1. OnCollisionEnter: プレイヤー衝突検出
/// 2. m_durabilityManager.DecreaseDurability(): 耐久値-1
/// 3. DemolishWall(): 耐久値が0に到達
/// 4. RayfireRigidで物理破壊
/// 5. ProcessFragmentsDelayed(): 破片処理
/// 6. OnWallDestroyedイベント発火
///    → EnergyFishSpawnerがこれを購読
/// 
/// 【重要な依存関係】
/// WallDurabilityManager → WallTextureController → テクスチャ更新
/// SpeedDetector → プレイヤー物理データ取得
/// RayFire → 3D物理破壊エンジン
/// 
/// 【設定項目】
/// - m_breakWallSetting: 耐久値、テクスチャ、破片設定
/// - m_dynamicTextureSetters: テクスチャ更新対象
/// - m_speedDetector: プレイヤー衝突検出器
/// 
/// 【注意点】
/// チャージ移動中でない衝突は無視されます
/// </summary>
public class BreakWall : MonoBehaviour
{
    // 壁が破壊された時に発火するイベント（壁の位置、プレイヤー位置、スケール、魚の数）
    public static event Action<Vector3, Vector3, Vector3, int> OnWallDestroyed;

    [SerializeField] private BreakWallSetting m_breakWallSetting;
    [SerializeField] private RayfireRigid m_rayfireRigid;
    [SerializeField] private SpeedDetector m_speedDetector;
    [SerializeField] private DynamicTextureSetter[] m_dynamicTextureSetters;

    private Collider m_collider;
    private WallDurabilityManager m_durabilityManager; // �ϋv�l�Ǘ�
    private WallTextureController m_textureController; // �e�N�X�`������
    private WallFragmentPhysics m_fragmentPhysics; // �j�Е������Z
    private bool m_isDestroyed; // �j��ς݃t���O
    private PlayerPhysicsData m_cachedPhysicsData; // �v���C���[�̕����f�[�^��L���b�V��
    private Rigidbody m_playerRigidBody; // �v���C���[��Rigidbody

    // 現在の耐久値を取得
    public int CurrentDurability => m_durabilityManager?.CurrentDurability ?? 0;

    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Start()
    {
        // 必須コンポーネントの検証
        if (!ValidateRequiredComponents())
        {
            enabled = false;
            return;
        }

        InitializeComponents();
        SetupManagers();
        m_textureController.UpdateTexture(CurrentDurability);
    }

    /// <summary>
    /// 必須コンポーネントの検証
    /// </summary>
    private bool ValidateRequiredComponents()
    {
        bool isValid = true;

        if (m_breakWallSetting == null)
        {
            Debug.LogError($"BreakWall: m_breakWallSetting is not assigned on {gameObject.name}");
            isValid = false;
        }
        else if (m_breakWallSetting.BreakWallTextureSetting == null)
        {
            Debug.LogError($"BreakWall: BreakWallTextureSetting is not assigned in {m_breakWallSetting.name}");
            isValid = false;
        }

        if (m_dynamicTextureSetters == null || m_dynamicTextureSetters.Length == 0)
        {
            Debug.LogError($"BreakWall: m_dynamicTextureSetters is not assigned on {gameObject.name}");
            isValid = false;
        }

        if (m_speedDetector == null)
        {
            Debug.LogError($"BreakWall: m_speedDetector is not assigned on {gameObject.name}");
            isValid = false;
        }

        return isValid;
    }

    /// <summary>
    /// コンポーネントの初期化
    /// </summary>
    private void InitializeComponents()
    {
        m_collider = GetComponent<Collider>();
        m_durabilityManager = new WallDurabilityManager(m_breakWallSetting.Durability);
        m_textureController = new WallTextureController(m_dynamicTextureSetters, m_breakWallSetting);
        m_fragmentPhysics = new WallFragmentPhysics();
    }

    /// <summary>
    /// 各マネージャーのイベント設定
    /// </summary>
    private void SetupManagers()
    {
        m_durabilityManager.OnDurabilityChanged += m_textureController.UpdateTexture;
        m_durabilityManager.OnDurabilityZero += DemolishWall;
    }

    /// <summary>
    /// オブジェクト破棄時のクリーンアップ
    /// </summary>
    private void OnDestroy()
    {
        if (m_durabilityManager != null)
        {
            m_durabilityManager.OnDurabilityChanged -= m_textureController.UpdateTexture;
            m_durabilityManager.OnDurabilityZero -= DemolishWall;
        }
    }

    /// <summary>
    /// プレイヤーとの衝突処理
    /// </summary>
    private void OnTriggerEnter(Collider collider)
    {
        // �j��ς݁A�܂��̓v���C���[�ȊO�Ƃ̏Փ˂͖���
        if (m_isDestroyed || !collider.gameObject.CompareTag("Player"))
            return;

        // チャージ移動中でない場合は無視
        if (!m_speedDetector.IsPlayerChargeMoving)
        {
            m_speedDetector.ResetDetector();
            return;
        }

        m_playerRigidBody = collider.GetComponent<Rigidbody>();
        // �v���C���[�̕����f�[�^��L���b�V��
        m_cachedPhysicsData = PlayerPhysicsData.FromCollisionAndDetector(collider, m_speedDetector);
        // �ϋv�l�����
        m_durabilityManager.DecreaseDurability();
        m_speedDetector.ResetDetector();
    }

    /// <summary>
    /// 壁を破壊する処理
    /// </summary>
    private void DemolishWall()
    {
        if (m_isDestroyed) return;

        m_isDestroyed = true;
        m_collider.enabled = false;
        m_textureController.HideTextureObjects();

        if (m_rayfireRigid != null)
        {
            // RayFireで壁を破壊
            m_rayfireRigid.Demolish();

            // �R���[�`���Ŕj�Џ�����x�����s�iRayFire�̏�����������҂j
            StartCoroutine(ProcessFragmentsDelayed());
        }
        else
        {
            // RayFireがない場合は即座に削除
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 破片処理を遅延実行するコルーチン
    /// RayFireの初期化完了を待ってから破片に物理演算を適用
    /// </summary>
    private IEnumerator ProcessFragmentsDelayed()
    {
        // RayFireの破壊処理が完了するまで1フレーム待機
        yield return null;

        // 破片に物理演算を適用
        ApplyPhysicsToFragments();

        // �C�x���g�ʒm
        NotifyWallDestroyed();

        // ���̃I�u�W�F�N�g��폜�i�j�Ђ͓Ɨ�����GameObject�j
        Destroy(gameObject);
    }

    /// <summary>
    /// 破片に物理演算を適用
    /// </summary>
    private void ApplyPhysicsToFragments()
    {
        // RayFireのfragmentsが生成されているか確認
        if (m_rayfireRigid.fragments == null || m_rayfireRigid.fragments.Count == 0)
        {
            Debug.LogWarning($"BreakWall: No fragments generated for {gameObject.name}");
            return;
        }

        var gameObjectFragments = ConvertToGameObjectList(m_rayfireRigid.fragments);

        if (gameObjectFragments.Count == 0)
        {
            Debug.LogWarning($"BreakWall: No valid fragments to process for {gameObject.name}");
            return;
        }

        m_fragmentPhysics.ApplyPhysicsToFragments(
            gameObjectFragments,
            m_cachedPhysicsData.Position,
            m_cachedPhysicsData.LinearVelocity,
            m_cachedPhysicsData.AngularVelocity,
            m_breakWallSetting
        );
    }

    /// <summary>
    /// RayfireRigidのリストをGameObjectのリストに変換
    /// </summary>
    private List<GameObject> ConvertToGameObjectList(List<RayfireRigid> rayfireFragments)
    {
        var gameObjects = new List<GameObject>(rayfireFragments.Count);

        for (int i = 0; i < rayfireFragments.Count; i++)
        {
            if (rayfireFragments[i] != null && rayfireFragments[i].gameObject != null)
            {
                gameObjects.Add(rayfireFragments[i].gameObject);
            }
        }

        return gameObjects;
    }

    /// <summary>
    /// 壁破壊イベントを通知
    /// </summary>
    private void NotifyWallDestroyed()
    {
        OnWallDestroyed?.Invoke(
            transform.position,
            m_cachedPhysicsData.Position,
            transform.localScale,
            m_breakWallSetting.EnergyFishNum
        );
    }
}
