using UnityEngine;

/// <summary>
/// メニュー入力を提供するインターフェース
/// 入力担当者はこのインターフェースを実装した新しいクラスを作成できる
/// 
/// 【引継ぎ用説明】
/// DefaultMenuInputProviderが実装しており、
/// メニュー画面の入力（移動・決定・キャンセル・終了）を提供
/// 
/// 【メソッド説明】
/// - GetMovementInput(): 上下左右の入力方向を返す
/// - IsDecisionPressed(): 決定ボタン（Enter等）が押されたか
/// - IsCancelPressed(): キャンセルボタン（Esc等）が押されたか
/// - IsQuitPressed(): 終了ボタン（Alt+F4等）が押されたか
/// 
/// 【実装時の注意】
/// 新しい入力処理が必要な場合、このインターフェースを実装した
/// 新しいクラスを作成し、MenuManagerで使用してください
/// </summary>
public interface IMenuInputProvider
{
    /// <summary>
    /// メニュー移動の入力方向を取得
    /// </summary>
    /// <returns>入力方向ベクトル（正規化不要）</returns>
    Vector2 GetMovementInput();

    /// <summary>
    /// 決定ボタンが押されたか
    /// </summary>
    bool IsDecisionPressed();

    /// <summary>
    /// キャンセル/戻るボタンが押されたか
    /// </summary>
    bool IsCancelPressed();

    /// <summary>
    /// 退出ボタンが押されたか
    /// </summary>
    
    bool IsQuitPressed();
}
