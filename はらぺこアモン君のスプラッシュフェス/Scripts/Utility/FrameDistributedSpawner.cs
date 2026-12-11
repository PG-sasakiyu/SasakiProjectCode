using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 複数フレームに分散してスポーン処理を実行するクラス
/// パフォーマンス対策として、1フレームあたりの処理数を制限
/// 
/// 【引継ぎ用説明】
/// 大量のオブジェクト生成時にフレームレート低下を防ぐため、
/// 複数フレームに処理を分散させます。
/// 
/// 【使用方法】
/// var spawner = new FrameDistributedSpawner(this, 5); // 1フレーム最大5個
/// spawner.Spawn(index => { /* 生成処理 */ }, 100); // 100個を分散生成
/// 
/// 【動作】
/// - totalCount <= maxSpawnPerFrameの場合：1フレームで全て処理
/// - totalCount > maxSpawnPerFrameの場合：コルーチンで複数フレームに分散
/// 
/// 【パフォーマンス効果】
/// フレーム分散により、1フレームあたりのCPU負荷を抑制して
/// フレームレート低下を防ぎます。
/// </summary>
public class FrameDistributedSpawner
{
    private readonly int m_maxSpawnPerFrame;
    private readonly MonoBehaviour m_monoBehaviour;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="monoBehaviour">コルーチン実行用のMonoBehaviour</param>
    /// <param name="maxSpawnPerFrame">1フレームあたりの最大処理数</param>
    public FrameDistributedSpawner(MonoBehaviour monoBehaviour, int maxSpawnPerFrame)
    {
        m_monoBehaviour = monoBehaviour ?? throw new ArgumentNullException(nameof(monoBehaviour));
        m_maxSpawnPerFrame = Mathf.Max(1, maxSpawnPerFrame);
    }

    /// <summary>
    /// スポーン処理を実行（フレーム分散対応）
    /// 
    /// 【パラメータ説明】
    /// - spawnAction: index（0～totalCount-1）を受け取って実行する処理
    /// - totalCount: 総処理数
    /// </summary>
    /// <param name="spawnAction">実行するスポーン処理</param>
    /// <param name="totalCount">総処理数</param>
    public void Spawn(Action<int> spawnAction, int totalCount)
    {
        if (spawnAction == null)
        {
            Debug.LogError("FrameDistributedSpawner: spawnAction is null");
            return;
        }

        if (totalCount <= 0)
        {
            return;
        }

        // フレーム分散が必要な場合
        if (totalCount > m_maxSpawnPerFrame)
        {
            m_monoBehaviour.StartCoroutine(SpawnOverFrames(spawnAction, totalCount));
        }
        else
        {
            // 1フレームで全て処理
            for (int i = 0; i < totalCount; i++)
            {
                spawnAction(i);
            }
        }
    }

    /// <summary>
    /// 複数フレームに分散してスポーン処理を実行
    /// </summary>
    private IEnumerator SpawnOverFrames(Action<int> spawnAction, int totalCount)
    {
        int spawnedCount = 0;

        while (spawnedCount < totalCount)
        {
            int spawnThisFrame = Mathf.Min(m_maxSpawnPerFrame, totalCount - spawnedCount);

            for (int i = 0; i < spawnThisFrame; i++)
            {
                spawnAction(spawnedCount + i);
            }

            spawnedCount += spawnThisFrame;
            yield return null;
        }
    }
}
