using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CallPause : MonoBehaviour
{
    // ポーズ状態変更イベント（true: ポーズ、false: 再開）
    public static event Action<bool> Pause;

    /// <summary>
    /// ポーズを呼び出す
    /// 時間を停止し、ポーズイベントを発火
    /// </summary>
    public void OnCallPause()
    {
        Time.timeScale = 0f;
        Pause?.Invoke(true);
    }

    /// <summary>
    /// ポーズを解除して再開
    /// 時間を通常速度に戻し、再開イベントを発火
    /// </summary>
    public void OnCallResume()
    {
        Time.timeScale = 1f;
        Pause?.Invoke(false);
    }
}
