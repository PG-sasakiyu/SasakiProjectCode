using UnityEngine;

/// <summary>
/// カメラの位置制御を行うクラス
/// プレイヤーの追従とステージ範囲内での移動制限を管理
/// 
/// 【引継ぎ用説明】
/// プレイヤーを追従しながら、ステージ範囲内に
/// カメラの表示範囲を制限
/// 
/// 【IStartTaskインターフェース】
/// StartOrder = 1で最初に実行される
/// CameraSetting（ProjectSettings）で設定値を管理
/// 
/// 【主な処理】
/// - LateUpdate()でプレイヤーを追従
/// - ステージ範囲（StageMin/Max）内にクランプ
/// - CameraShaker.shakeOffsetを加算して揺れを適用
/// 
/// 【パラメータ】
/// cameraSetting.FieldOfView: カメラの視野角
/// cameraSetting.ZoomByEvolution: ズーム距離
/// cameraSetting.StageMin/Max: ステージ境界
/// </summary>
public class CameraPositionControl : MonoBehaviour, IStartTask
{
    [SerializeField]
    private CameraSetting cameraSetting;

    [SerializeField]
    private float zoomSmoothTime = 0.2f;

    // カメラコンポーネントへの参照
    private Camera targetCamera;
    // 追従対象のプレイヤー
    private PlayerState m_playerState;
    // カメラの揺れオフセット
    private Vector3 shakeOffset;
    private float currentZ;
    private float zoomVelocity;

    public int StartOrder => 1;

    public void OnStartTask(GameObject context)
    {
        var playerState = context?.GetComponent<PlayerState>();
        OnGameStart(playerState);
    }

    /// <summary>
    /// ゲーム開始時の初期化処理
    /// </summary>
    public void OnGameStart(PlayerState playerState)
    {
        m_playerState = playerState;
        targetCamera = GetComponent<Camera>();
        targetCamera.fieldOfView = cameraSetting != null ? cameraSetting.FieldOfView : 30f;
        shakeOffset = Vector3.zero;
        currentZ = m_playerState != null && cameraSetting != null
            ? cameraSetting.ZoomByEvolution[m_playerState.PlayerChangerLevel]
            : 5f;
        zoomVelocity = 0f;
    }

    /// <summary>
    /// LateUpdateでカメラ位置を更新
    /// プレイヤーの移動後に実行されるため、滑らかな追従が可能
    /// </summary>
    public void LateUpdate()
    {
        if (m_playerState == null) return;

        Vector3 playerPos = m_playerState.SelfPosition();
        float targetZ = cameraSetting != null ? cameraSetting.ZoomByEvolution[m_playerState.PlayerChangerLevel] : 5f;
        currentZ = Mathf.SmoothDamp(currentZ, targetZ, ref zoomVelocity, zoomSmoothTime);

        // カメラの視野範囲を計算
        Vector2 halfViewSize = CalculateHalfViewSize(currentZ);

        // ステージ範囲内にカメラ位置をクランプ
        float clampMinX = cameraSetting.StageMin.x + halfViewSize.x;
        float clampMaxX = cameraSetting.StageMax.x - halfViewSize.x;
        float clampMinY = cameraSetting.StageMin.y + halfViewSize.y;
        float clampMaxY = cameraSetting.StageMax.y - halfViewSize.y;

        // 目標位置を計算（ステージ範囲内に制限）
        Vector3 desiredPos = new Vector3(
            Mathf.Clamp(playerPos.x, clampMinX, clampMaxX),
            Mathf.Clamp(playerPos.y, clampMinY, clampMaxY),
            -currentZ
        );

        // 揺れオフセットを適用してカメラを移動
        MoveCamera(desiredPos + shakeOffset);
    }

    /// <summary>
    /// カメラの視野範囲（半分のサイズ）を計算
    /// </summary>
    /// <param name="cameraZ">カメラのZ軸距離</param>
    /// <returns>視野の幅と高さの半分</returns>
    private Vector2 CalculateHalfViewSize(float cameraZ)
    {
        float fovRad = targetCamera.fieldOfView * Mathf.Deg2Rad;
        float halfHeight = Mathf.Abs(cameraZ) * Mathf.Tan(fovRad / 2f);
        float halfWidth = halfHeight * targetCamera.aspect;
        return new Vector2(halfWidth, halfHeight);
    }

    /// <summary>
    /// カメラを指定位置に移動
    /// </summary>
    /// <param name="desiredPos">目標位置</param>
    private void MoveCamera(Vector3 desiredPos)
    {
        transform.position = desiredPos;
        transform.rotation = Quaternion.identity;
    }

    /// <summary>
    /// CameraShakerから呼び出される揺れオフセットを設定
    /// </summary>
    public void SetShakeOffset(Vector3 offset)
    {
        shakeOffset = offset;
    }

    /// <summary>
    /// 揺れオフセットをリセット
    /// </summary>
    public void ResetShakeOffset()
    {
        shakeOffset = Vector3.zero;
    }
}
