using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using RayFire;

/// <summary>
/// 壁破壊時の速度伝達をテストするための診断ツール
/// BreakWall/RayfireRigidと同じGameObjectにアタッチして使用
/// </summary>
public class BreakWallTestTool : MonoBehaviour
{
    public RayfireRigid rayfireRigid;
    public Rigidbody playerRigidbody;

    [Header("Player velocities used for test")]
    public Vector3 playerLinearVelocity = Vector3.zero; // テスト用プレイヤー線形速度
    public Vector3 playerAngularVelocity = Vector3.zero; // テスト用プレイヤー角速度

    [Header("Transfer settings")]
    public float maxEffectDistance = 5.0f; // 効果範囲の最大距離
    public float impulseMultiplier = 1.0f; // インパルスに適用するスケール
    public int delayFixedFrames = 1; // 力を適用する前の待機フレーム数（RayFireの内部処理待ち）

    public bool ignoreCollisionsTemporarily = true; // 一時的に衝突を無視するか
    public float ignoreDuration = 0.2f; // 衝突無視の継続時間（秒）

    // 速度伝達モード
    public enum TransferMode { DirectSetVelocity, AddImpulse, DelayedAddImpulse, IgnoreCollisionThenImpulse }
    public TransferMode mode = TransferMode.AddImpulse;

    public bool logVerbose = true; // 詳細ログを出力するか

    /// <summary>
    /// 破片診断を実行（コンテキストメニューから呼び出し可能）
    /// </summary>
    [ContextMenu("Run Fragment Diagnostic")]
    public void RunDiagnostic() {
        StartCoroutine(RunDiagnosticCoroutine());
    }

    /// <summary>
    /// 診断処理のコルーチン
    /// </summary>
    private IEnumerator RunDiagnosticCoroutine()
    {
        if (rayfireRigid == null)
        {
            Debug.LogWarning("BreakWallTestTool: rayfireRigid is not assigned.");
            yield break;
        }
        if (playerRigidbody == null)
        {
            Debug.LogWarning("BreakWallTestTool: playerRigidbody is not assigned.");
            yield break;
        }

        // 破片が生成されるまで待機
        int tries = 0;
        while ((rayfireRigid.fragments == null || !rayfireRigid.fragments.Any()) && tries < 6)
        {
            if (logVerbose) Debug.Log("BreakWallTestTool: waiting for fragments to appear... try=" + tries);
            tries++;
            yield return new WaitForFixedUpdate();
        }

        var fragments = rayfireRigid.fragments;
        if (fragments == null || !fragments.Any())
        {
            Debug.LogWarning("BreakWallTestTool: no fragments found after waiting.");
            yield break;
        }

        Collider playerCollider = playerRigidbody.GetComponent<Collider>();

        // 一時的にプレイヤーと破片の衝突を無視
        List<Collider> ignoredPairs = new List<Collider>();
        if (ignoreCollisionsTemporarily && playerCollider != null)
        {
            foreach (var f in fragments)
            {
                if (f == null) continue;
                var col = f.GetComponent<Collider>();
                if (col == null) continue;
                Physics.IgnoreCollision(col, playerCollider, true);
                ignoredPairs.Add(col);
            }
        }

        // 物理演算が安定するまで待機
        for (int i = 0; i < delayFixedFrames; i++) yield return new WaitForFixedUpdate();

        Vector3 playerPos = playerRigidbody.position;

        // 各破片に速度を適用
        foreach (var fragment in fragments)
        {
            if (fragment == null) continue;
            var rb = fragment.GetComponent<Rigidbody>();
            if (rb == null) continue;

            Vector3 fragmentPos = fragment.transform.position;
            float distance = Vector3.Distance(fragmentPos, playerPos);
            // 距離に応じた減衰計算
            float attenuation = Mathf.Clamp01(1.0f - (distance / maxEffectDistance));

            Vector3 desiredVel = playerLinearVelocity * attenuation;
            Vector3 desiredAngular = playerAngularVelocity * attenuation;

            if (logVerbose)
            {
                Debug.LogFormat("Fragment '{0}' dist={1:F2} attenuation={2:F2} beforeVel={3} beforeAng={4}",
                    fragment.name, distance, attenuation, rb.linearVelocity, rb.angularVelocity);
            }

            // 選択されたモードで速度を適用
            switch (mode)
            {
                case TransferMode.DirectSetVelocity:
                    rb.linearVelocity = desiredVel * impulseMultiplier;
                    rb.angularVelocity = desiredAngular * impulseMultiplier;
                    break;

                case TransferMode.AddImpulse:
                    rb.AddForce(desiredVel * rb.mass * impulseMultiplier, ForceMode.Impulse);
                    rb.AddTorque(desiredAngular * rb.mass * impulseMultiplier, ForceMode.Impulse);
                    break;

                case TransferMode.DelayedAddImpulse:
                    // 破片ごとに遅延コルーチンをスケジュール
                    StartCoroutine(ApplyDelayedImpulse(rb, desiredVel, desiredAngular));
                    break;

                case TransferMode.IgnoreCollisionThenImpulse:
                    rb.AddForce(desiredVel * rb.mass * impulseMultiplier, ForceMode.Impulse);
                    rb.AddTorque(desiredAngular * rb.mass * impulseMultiplier, ForceMode.Impulse);
                    break;
            }

            if (logVerbose)
            {
                Debug.LogFormat("Fragment '{0}' afterVel={1} afterAng={2}", fragment.name, rb.linearVelocity, rb.angularVelocity);
            }
        }

        // 衝突無視を解除
        if (ignoredPairs.Count > 0)
        {
            float t = 0f;
            while (t < ignoreDuration)
            {
                t += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
            foreach (var col in ignoredPairs)
            {
                if (col != null && playerCollider != null) Physics.IgnoreCollision(col, playerCollider, false);
            }
        }

        if (logVerbose) Debug.Log("BreakWallTestTool: diagnostic finished.");
    }

    /// <summary>
    /// 遅延してインパルスを適用するコルーチン
    /// </summary>
    private IEnumerator ApplyDelayedImpulse(Rigidbody rb, Vector3 desiredVel, Vector3 desiredAngular)
    {
        yield return new WaitForFixedUpdate();
        rb.AddForce(desiredVel * rb.mass * impulseMultiplier, ForceMode.Impulse);
        rb.AddTorque(desiredAngular * rb.mass * impulseMultiplier, ForceMode.Impulse);
    }
}
