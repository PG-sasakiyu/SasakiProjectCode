using System;
using UnityEngine;

/// <summary>
/// 壁の耐久値を管理するクラス
/// 耐久値の増減とイベント通知を行う
/// 
/// 【引継ぎ用説明】
/// WallDurabilityManager（値を管理）
///   ↓ イベント通知
/// WallTextureController（テクスチャ更新）
/// BreakWall（破壊時の処理）
/// 
/// という依存関係で動きます。
/// 
/// 【使用方法】
/// var manager = new WallDurabilityManager(3);  // 耐久値3で初期化
/// manager.OnDurabilityChanged += (durability) => { ... };  // 変化時
/// manager.OnDurabilityZero += () => { ... };               // 0になった時
/// manager.DecreaseDurability();  // 1減らす
/// 
/// 【イベント説明】
/// - OnDurabilityChanged: 耐久値が変わったらその新値と共に発火
/// - OnDurabilityZero: 耐久値が0以下になったら発火
/// 
/// 【重要】
/// プレイヤーが壁に衝突したら、BreakWallが
/// DecreaseDurability()を複数回呼び出します
/// </summary>
public class WallDurabilityManager
{
    // 現在の耐久値
    private int currentDurability;
    // 初期耐久値
    private readonly int initialDurability;

    // 現在の耐久値を取得
    public int CurrentDurability => currentDurability;

    // 耐久値が変化した時のイベント（新しい耐久値を通知）
    public event Action<int> OnDurabilityChanged;
    // 耐久値が0になった時のイベント
    public event Action OnDurabilityZero;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="initialDurability">初期耐久値</param>
    public WallDurabilityManager(int initialDurability)
    {
        this.initialDurability = initialDurability;
        this.currentDurability = initialDurability;
    }

    /// <summary>
    /// 耐久値を1減らす
    /// </summary>
    public void DecreaseDurability()
    {
        currentDurability--;
        Debug.Log($"WallDurabilityManager: Durability decreased to {currentDurability}");
        
        // 耐久値変更イベントを発火
        OnDurabilityChanged?.Invoke(currentDurability);
        
        // 耐久値が0以下になった場合はイベントを発火
        if (currentDurability <= 0)
        {
            Debug.Log("WallDurabilityManager: Durability reached 0");
            OnDurabilityZero?.Invoke();
        }
    }

    /// <summary>
    /// 耐久値を初期値にリセット
    /// </summary>
    public void Reset()
    {
        currentDurability = initialDurability;
    }
}
