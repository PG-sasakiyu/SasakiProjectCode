using UnityEngine;

/// <summary>
/// スポーン座標を生成するジェネレータ
/// 複数回の座標生成処理をカプセル化
/// 
/// 【引継ぎ用説明】
/// SpawnPositionCalculatorをラップして、
/// 壊れたオブジェクトの周辺にオブジェクトを生成する位置を計算します。
/// 
/// 【使用例】
/// var generator = new SpawnPositionGenerator(calculator, wallPos, playerPos, wallScale);
/// Vector3 spawnPos = generator.GetNextPosition();
/// 
/// 【パラメータ説明】
/// - calculator: 位置計算ロジック
/// - brokenObjectPos: 壊れたオブジェクト（壁など）の位置
/// - playerPos: プレイヤーの位置
/// - brokenObjectScale: 壊れたオブジェクトのスケール（スポーン範囲として使用）
/// 
/// 【実装のポイント】
/// 呼び出すたびに異なるランダム位置が返されます（距離制約あり）
/// </summary>
public class SpawnPositionGenerator
{
    private readonly SpawnPositionCalculator m_calculator;
    private readonly Vector3 m_brokenObjectPos;
    private readonly Vector3 m_playerPos;
    private readonly Vector3 m_brokenObjectScale;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public SpawnPositionGenerator(
        SpawnPositionCalculator calculator,
        Vector3 brokenObjectPos,
        Vector3 playerPos,
        Vector3 brokenObjectScale)
    {
        m_calculator = calculator;
        m_brokenObjectPos = brokenObjectPos;
        m_playerPos = playerPos;
        m_brokenObjectScale = brokenObjectScale;
    }

    /// <summary>
    /// 次のスポーン座標を取得
    /// </summary>
    public Vector3 GetNextPosition()
    {
        var (spawnPos, _) = m_calculator.CalculateSpawnPositionAndDirection(
            m_brokenObjectPos,
            m_playerPos,
            m_brokenObjectScale
        );
        return spawnPos;
    }
}
