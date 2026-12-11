using System.Collections.Generic;
using UnityEngine;
using stage;

/// <summary>
/// 壁の破片に物理演算を適用するクラス
/// プレイヤーの速度を破片に伝播し、自動削除を設定
/// 
/// 【引継ぎ用説明】
/// 壊れた壁の破片を生成する際に呼び出され：
/// 1. プレイヤーの速度を破片に付与
/// 2. 距離に応じた減衰計算
/// 3. 自動削除スケジュールを設定
/// 
/// 【計算処理】
/// プレイヤーと破片の距離に応じて、速度の減衰係数を計算
/// 距離が遠いほど受ける力が小さくなります
/// 
/// 【パフォーマンス最適化】
/// キャッシュベクトル (cachedToFragment) を使用して
/// GC（ガベージコレクション）を削減しています
/// </summary>
public class WallFragmentPhysics
{
    // 計算用の一時ベクトル（GC削減）
    private Vector3 cachedToFragment;

    /// <summary>
    /// 破片に物理演算を適用
    /// </summary>
    /// <param name="fragments">破片のリスト</param>
    /// <param name="playerPosition">プレイヤーの位置</param>
    /// <param name="playerLinearVelocity">プレイヤーの線形速度</param>
    /// <param name="playerAngularVelocity">プレイヤーの角速度</param>
    /// <param name="setting">壁破壊設定</param>
    public void ApplyPhysicsToFragments(
        List<GameObject> fragments,
        Vector3 playerPosition,
        Vector3 playerLinearVelocity,
        Vector3 playerAngularVelocity,
        BreakWallSetting setting)
    {
        if (fragments == null || fragments.Count == 0)
        {
            Debug.LogWarning("WallFragmentPhysics: No fragments to apply physics to");
            return;
        }

        int fragmentCount = fragments.Count;
        float maxEffectDistance = setting.MaxEffectDistance;
        float velocityMultiplier = setting.FlagmentVelocityIncreaseRate;

        // 各破片に速度と自動削除を設定
        for (int i = 0; i < fragmentCount; i++)
        {
            var fragment = fragments[i];
            if (fragment == null) continue;

            // 距離に応じた減衰係数を計算
            float attenuation = CalculateAttenuation(fragment.transform.position, playerPosition, maxEffectDistance);
            // 物理演算を適用
            ApplyPhysicsToFragment(fragment, playerLinearVelocity, playerAngularVelocity, velocityMultiplier, attenuation);
            // 自動削除を設定
            SetupAutoDelete(fragment, setting);
        }
    }

    /// <summary>
    /// 距離に応じた減衰係数を計算
    /// </summary>
    /// <param name="fragmentPosition">破片の位置</param>
    /// <param name="playerPosition">プレイヤーの位置</param>
    /// <param name="maxEffectDistance">最大影響距離</param>
    /// <returns>減衰係数（0～1）</returns>
    private float CalculateAttenuation(Vector3 fragmentPosition, Vector3 playerPosition, float maxEffectDistance)
    {
        // ベクトルの差分計算（GC削減のため各成分を個別に計算）
        cachedToFragment.x = fragmentPosition.x - playerPosition.x;
        cachedToFragment.y = fragmentPosition.y - playerPosition.y;
        cachedToFragment.z = fragmentPosition.z - playerPosition.z;

        // 距離の二乗を計算
        float distanceSq = cachedToFragment.x * cachedToFragment.x +
                          cachedToFragment.y * cachedToFragment.y +
                          cachedToFragment.z * cachedToFragment.z;

        float distance = Mathf.Sqrt(distanceSq);
        // 距離に応じた減衰（遠いほど小さくなる）
        return Mathf.Clamp01(1.0f - (distance / maxEffectDistance));
    }

    /// <summary>
    /// 個々の破片に物理演算を適用
    /// </summary>
    private void ApplyPhysicsToFragment(
        GameObject fragment,
        Vector3 linearVelocity,
        Vector3 angularVelocity,
        float velocityMultiplier,
        float attenuation)
    {
        // Rigidbodyの存在チェック
        var rb = fragment.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning($"WallFragmentPhysics: Fragment {fragment.name} has no Rigidbody");
            return;
        }

        // Rigidbodyが有効かチェック
        if (!rb.isKinematic)
        {
            // 最終的な速度倍率を計算（減衰値を考慮）
            float finalMultiplier = velocityMultiplier * attenuation;

            // AddForceを使用せずに直接速度を設定（RayFireの直後は直接設定の方が安全）
            // ただし、null参照を避けるため追加のチェックを実施
            try
            {
                rb.linearVelocity = linearVelocity * finalMultiplier;
                rb.angularVelocity = angularVelocity * attenuation;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"WallFragmentPhysics: Failed to set velocity on fragment {fragment.name}: {e.Message}");
            }
        }
        else
        {
            Debug.LogWarning($"WallFragmentPhysics: Fragment {fragment.name} Rigidbody is kinematic, skipping velocity assignment");
        }
    }

    /// <summary>
    /// 破片に自動削除コンポーネントを設定
    /// </summary>
    private void SetupAutoDelete(GameObject fragment, BreakWallSetting setting)
    {
        if (fragment == null) return;

        var fragmentAutoDelete = fragment.GetComponent<AutoFlagmentDelete>();
        if (fragmentAutoDelete != null)
        {
            fragmentAutoDelete.StartAutoDelete(setting.StartFadeTime, setting.FadeDuration);
        }
        else
        {
            Debug.LogWarning($"WallFragmentPhysics: Fragment {fragment.name} has no AutoFlagmentDelete component");
        }
    }
}
