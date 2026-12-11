// PhysicsManager.h
#pragma once
#include "..\MainProject\Base\StageManager.h"
#include "..\Object\GameObject.h"

/// <summary>
/// 物理演算の全体を管理するクラス
/// 外力の適用、スリープ状態の管理などを制御します
/// </summary>
class PhysicsManager {
public:
    //シングルトンインスタンスの取得
    static PhysicsManager* GetInstance() {
        static PhysicsManager instance;
        return &instance;
    }

    /// <summary>
    /// 各オブジェクトに対して重力や空気抵抗などの外力を適用する
    /// </summary>
    void UpdateForces(StageManager& stageManager, float deltaTime);

    /// <summary>
    /// 速度・角速度を用いて座標・回転を更新し、スリープ状態を評価する
    /// </summary>
    void UpdateVelocitiesAndPositions(StageManager& stageManager, float deltaTime);

private:
    PhysicsManager() = default;
    ~PhysicsManager() = default;

    /// <summary>
    /// 重力による下向きの速度加算を行います
    /// </summary>
    void ApplyGravity(GameObject* targetObject, float deltaTime);

    /// <summary>
    /// 空気抵抗や摩擦による速度と角速度の減衰を行います
    /// </summary>
    void ApplyDamping(GameObject* targetObject, float deltaTime);

    /// <summary>
    /// 速度を用いて位置座標を更新します
    /// </summary>
    void IntegrateVelocity(GameObject* targetObject, float deltaTime);

    /// <summary>
    /// 角速度を用いてクォータニオンを更新します
    /// </summary>
    void IntegrateRotation(GameObject* targetObject, float deltaTime);

    /// <summary>
    /// クォータニオンから、エディタ等での表示用オイラー角を再計算して同期します
    /// </summary>
    void UpdateEulerAngles(GameObject* targetObject);

    /// <summary>
    /// 動きが止まりかけているかを評価し、条件を満たせばオブジェクトをスリープにします
    /// </summary>
    void EvaluateSleepState(GameObject* targetObject, float deltaTime);

    /// <summary>
    /// オブジェクトが静止する際、角度が直角に近い場合は直角に補正します
    /// </summary>
    void CorrectRotationToRightAngles(GameObject* targetObject);
};