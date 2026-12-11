using System;
using UnityEngine;

/// <summary>
/// プールされたオブジェクトの生存時間を管理する汎用クラス
/// 指定時間経過後に自動的にプールへの返却をリクエスト
/// 
/// 【引継ぎ用説明】
/// オブジェクトプール内のオブジェクトが、スポーン後に
/// 一定時間経過したら自動削除するための管理クラスです。
/// EnergyFish、Coin破片など、一時的に存在するオブジェクトに使用します。
/// 
/// 【使用方法】
/// var manager = new PooledObjectLifetimeManager(5.0f); // 5秒で削除
/// manager.RecordSpawnTime();  // スポーン時に呼び出す
/// manager.SetLifetimeExpiredCallback(() => pool.Return(obj));
/// 
/// // 毎フレームUpdate()で呼び出す
/// void Update()
/// {
///     manager.CheckLifetime();
/// }
/// 
/// 【オプション機能】
/// - InGameTimerを設定すると、ゲーム内時間を使用
/// - 設定しない場合はTime.timeを使用
/// 
/// 【重要なメソッド】
/// - RecordSpawnTime(): スポーン時に現在時刻を記録
/// - CheckLifetime(): 毎フレーム生存時間をチェック
/// - GetElapsedTime(): 経過時間を取得
/// - GetRemainingTime(): 残り生存時間を取得
/// </summary>
public class PooledObjectLifetimeManager
{
    private readonly float m_lifeTime;
    private float m_spawnTime;
    private InGameTimer m_inGameTimer;
    private Action m_onLifetimeExpired;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="lifeTime">生存時間（秒）</param>
    public PooledObjectLifetimeManager(float lifeTime)
    {
        m_lifeTime = lifeTime;
    }

    /// <summary>
    /// ゲーム内タイマー参照を設定（オプション）
    /// 設定しない場合はTime.timeを使用
    /// </summary>
    /// <param name="timer">ゲーム内タイマー</param>
    public void SetInGameTimer(InGameTimer timer)
    {
        m_inGameTimer = timer;
    }

    /// <summary>
    /// スポーン時刻を記録
    /// プールから取得された時に呼び出す
    /// </summary>
    public void RecordSpawnTime()
    {
        m_spawnTime = GetCurrentTime();
    }

    /// <summary>
    /// 生存時間切れ時のコールバックを設定
    /// </summary>
    /// <param name="callback">生存時間切れ時に呼ばれるコールバック</param>
    public void SetLifetimeExpiredCallback(Action callback)
    {
        m_onLifetimeExpired = callback;
    }

    /// <summary>
    /// 生存時間をチェック
    /// 毎フレームUpdateから呼び出す
    /// </summary>
    public void CheckLifetime()
    {
        float currentTime = GetCurrentTime();
        
        if (currentTime - m_spawnTime > m_lifeTime)
        {
            m_onLifetimeExpired?.Invoke();
        }
    }

    /// <summary>
    /// 現在の経過時間を取得
    /// </summary>
    /// <returns>現在の時刻</returns>
    public float GetElapsedTime()
    {
        return GetCurrentTime() - m_spawnTime;
    }

    /// <summary>
    /// 残り生存時間を取得
    /// </summary>
    /// <returns>残り時間（秒）</returns>
    public float GetRemainingTime()
    {
        float elapsed = GetElapsedTime();
        return Mathf.Max(0f, m_lifeTime - elapsed);
    }

    /// <summary>
    /// 生存時間を延長
    /// </summary>
    /// <param name="additionalTime">追加時間（秒）</param>
    public void ExtendLifetime(float additionalTime)
    {
        m_spawnTime -= additionalTime;
    }

    /// <summary>
    /// 現在時刻を取得
    /// </summary>
    private float GetCurrentTime()
    {
        return m_inGameTimer != null ? m_inGameTimer.ElapsedTime : Time.time;
    }

    /// <summary>
    /// リセット
    /// プールに返却される時に呼び出す
    /// </summary>
    public void Reset()
    {
        m_spawnTime = 0f;
        m_onLifetimeExpired = null;
    }
}
