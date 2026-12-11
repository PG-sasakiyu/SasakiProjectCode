/// <summary>
/// エネルギーフィッシュの移動モード定義
/// 
/// 【引継ぎ用説明】
/// - Stay: 同じ位置に留まる
/// - BackAndForceTrip: 複数の指定点を往復（最終地点から戻る）
/// - LoopedTrip: 複数の指定点をループ循環
/// - Back: 元の位置に帰還
/// - ForcedMove: 壁破壊時などに強制的に移動される
/// - Escape: プレイヤーから逃走
/// 
/// 【遷移関係】
/// Start時のmoveMode → UpdateMoveMode()で常に確認
/// プレイヤー検出 → Escapeモードに遷移
/// 生存時間切れ → Backモードに遷移
/// 生成直後 → ForcedMoveで一時的に移動
/// </summary>
public enum EnergyFishMoveMode
{
    Stay,            // 待機
    BackAndForceTrip, // 往復移動
    LoopedTrip,      // ループ移動
    Back,            // 元の位置に戻る
    ForcedMove,      // 強制移動（壁破壊時など）
    Escape           // 逃走
}
