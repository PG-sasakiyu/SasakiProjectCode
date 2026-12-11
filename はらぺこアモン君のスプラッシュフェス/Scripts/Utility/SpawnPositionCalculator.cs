using UnityEngine;

/// <summary>
/// オブジェクトのスポーン位置を計算する汎用クラス
/// プレイヤーからの距離制約を考慮して、指定範囲内のランダムな位置を計算
/// 
/// 【引継ぎ用説明】
/// EnergyFish生成時などで使用。プレイヤーから一定距離離れた位置に
/// ランダムにオブジェクトを配置するための計算を行います。
/// 
/// 【計算方法】
/// 1. スポーン範囲内でランダムな位置を生成
/// 2. プレイヤーからの距離を計算
/// 3. 最小距離・最大距離を超えていれば補正
/// 
/// 【パラメータ説明】
/// - minDistance: プレイヤーから最小このくらい離れた位置
/// - maxDistance: プレイヤーから最大このくらい離れた位置
///   これらの範囲内に調整されます
/// 
/// 【戻り値】
/// (position, direction) タプル
/// - position: スポーン位置のワールド座標
/// - direction: プレイヤーからこのオブジェクトへの方向ベクトル
/// 
/// 【実装のポイント】
/// 生成位置がプレイヤーと同じ場合、デフォルト方向(1,0,0)が返ります
/// </summary>
public class SpawnPositionCalculator
{
    private readonly float m_minSpawnDistanceFromPlayer;
    private readonly float m_maxSpawnDistanceFromPlayer;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="minDistance">プレイヤーからの最小生成距離</param>
    /// <param name="maxDistance">プレイヤーからの最大生成距離</param>
    public SpawnPositionCalculator(float minDistance, float maxDistance)
    {
        m_minSpawnDistanceFromPlayer = minDistance;
        m_maxSpawnDistanceFromPlayer = maxDistance;
    }

    /// <summary>
    /// スポーン位置と方向を計算
    /// </summary>
    /// <param name="spawnAreaCenter">スポーン範囲の中心位置</param>
    /// <param name="referencePosition">基準位置（通常はプレイヤー位置）</param>
    /// <param name="spawnAreaSize">スポーン範囲のサイズ</param>
    /// <returns>計算されたスポーン位置と基準位置からの方向ベクトル</returns>
    public (Vector3 position, Vector3 direction) CalculateSpawnPositionAndDirection(
        Vector3 spawnAreaCenter,
        Vector3 referencePosition,
        Vector3 spawnAreaSize)
    {
        Vector3 halfSize = spawnAreaSize * 0.5f;
        float minDistSq = m_minSpawnDistanceFromPlayer * m_minSpawnDistanceFromPlayer;
        float maxDistSq = m_maxSpawnDistanceFromPlayer * m_maxSpawnDistanceFromPlayer;

        // ランダムな位置を生成
        Vector3 randomInBounds = new Vector3(
            Random.Range(-halfSize.x, halfSize.x),
            Random.Range(-halfSize.y, halfSize.y),
            0f
        );

        Vector3 spawnPos = spawnAreaCenter + randomInBounds;
        spawnPos.z = referencePosition.z;

        // 基準位置からの距離を計算
        Vector3 toSpawn = spawnPos - referencePosition;
        toSpawn.z = 0f;
        float distSq = toSpawn.sqrMagnitude;

        // 生成範囲外の場合、最小距離に補正
        if (distSq < minDistSq || distSq > maxDistSq)
        {
            if (distSq <= 0.001f)
            {
                toSpawn = new Vector3(1f, 0f, 0f);
            }
            else
            {
                toSpawn.Normalize();
            }
            toSpawn *= m_minSpawnDistanceFromPlayer;
            spawnPos = new Vector3(referencePosition.x + toSpawn.x, referencePosition.y + toSpawn.y, spawnPos.z);
        }
        else
        {
            toSpawn.Normalize();
        }

        return (spawnPos, toSpawn);
    }

    /// <summary>
    /// シンプルなランダム位置計算（距離制約なし）
    /// </summary>
    /// <param name="center">中心位置</param>
    /// <param name="size">範囲サイズ</param>
    /// <returns>計算されたランダム位置</returns>
    public Vector3 CalculateRandomPosition(Vector3 center, Vector3 size)
    {
        Vector3 halfSize = size * 0.5f;
        Vector3 randomOffset = new Vector3(
            Random.Range(-halfSize.x, halfSize.x),
            Random.Range(-halfSize.y, halfSize.y),
            Random.Range(-halfSize.z, halfSize.z)
        );
        return center + randomOffset;
    }
}
