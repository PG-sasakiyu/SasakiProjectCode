using UnityEngine;

/// <summary>
/// エネルギーフィッシュの初期化設定を担当するインターフェース
/// 
/// 【引継ぎ用説明】
/// フィッシュ生成時の初期化処理を抽象化したインターフェース
/// EnergyFishSetupHandlerがこれを実装しています
/// </summary>
public interface IFishSetupHandler
{
    /// <summary>
    /// フィッシュをセットアップ
    /// スポーン位置、回転、プール初期化、強制移動を一括設定
    /// </summary>
    void SetupFish(EnergyFishMove fish, Vector3 spawnPos, Vector3 playerPos, float forceMoveTime);
}

/// <summary>
/// エネルギーフィッシュの初期化設定を実行
/// 位置・回転・コールバック・初期化処理を統一管理
/// 
/// 【引継ぎ用説明】
/// IFishSetupHandlerの実装クラス
/// 以下の処理を順序立てて実行します：
/// 
/// 1. 位置と回転を設定（スポーン位置に移動、ランダム回転）
/// 2. IPoolableコールバック実行（OnSpawnFromPool）
/// 3. プレイヤーから遠ざかる強制移動を設定
/// 
/// 【注意点】
/// - fish.SetForcedMove()を呼び出して、一時的に移動制御を奪う
/// - IPoolableを実装していないコンポーネントでもfishは生成されるが、
///   プール初期化が呼ばれないため、OnSpawnFromPoolの処理が保証されない
/// </summary>
public class EnergyFishSetupHandler : IFishSetupHandler
{
    /// <summary>
    /// フィッシュをセットアップ
    /// </summary>
    public void SetupFish(EnergyFishMove fish, Vector3 spawnPos, Vector3 playerPos, float forceMoveTime)
    {
        // 位置と回転を設定
        fish.transform.position = spawnPos;
        fish.transform.rotation = Random.rotation;

        // IPoolableインターフェースの初期化を呼び出し
        if (fish is IPoolable poolable)
        {
            poolable.OnSpawnFromPool();
        }

        // プレイヤー方向へ強制移動
        Vector3 direction = (spawnPos - playerPos).normalized;
        Vector2 forcedDir = new Vector2(direction.x, direction.z);
        fish.SetForcedMove(forcedDir, forceMoveTime);
    }
}
