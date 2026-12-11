using UnityEngine;
using System;

/// <summary>
/// コンボ数を管理するクラス
/// 
/// 【引継ぎ用説明】
/// InGameTimerを参照して、コイン獲得時刻を記録
/// 前回獲得からcomboTimeLimit秒以内なら+1、超過したら1にリセット
/// 
/// 【使用方法】
/// var combo = new ComboCheck(timer, 5.0f);  // 5秒のコンボ時間制限
/// combo.AddCombo();  // コイン獲得時に呼び出す
/// int count = combo.ComboCount;  // 現在のコンボ数取得
/// 
/// 【パラメータ】
/// - comboTimeLimit: コンボ継続の時間制限（秒）
/// </summary>
public class ComboCheck 
{
    private  int comboCount;
    public int ComboCount => comboCount;

    private InGameTimer inGameTimer;
    private float lastGetTime;
    private float comboTimeLimit;
    private Action<int> onComboBreak;
    private bool hasExpired = false;
    private float remainTimeToBlinkStart = -1f;
    private bool hasBlinkThresholdNotified = false;

    public event Action<float> ComboRemainTimeThresholdReached;

    public ComboCheck(InGameTimer timer, float comboTimeLimit, Action<int> onComboBreak = null)
    {
        inGameTimer = timer;
        this.comboTimeLimit = comboTimeLimit;
        this.onComboBreak = onComboBreak;
        comboCount = 0;
        lastGetTime = -1f;
        hasExpired = false;
        remainTimeToBlinkStart = -1f;
        hasBlinkThresholdNotified = false;
    }

    public void AddCombo()
    {
        float currentTime = inGameTimer.ElapsedTime;
        if (lastGetTime < 0f || currentTime - lastGetTime <= comboTimeLimit)
        {
            comboCount++;
        }
        else
        {
            comboCount = 1;
        }
        lastGetTime = currentTime;
        hasExpired = false;
        hasBlinkThresholdNotified = false;
    }

    /// <summary>
    /// コンボの時間切れをチェックする。Updateなどから定期的に呼び出す。
    /// </summary>
    public void CheckTimeout()
    {
        if (comboCount > 0 && lastGetTime >= 0f)
        {
            float currentTime = inGameTimer.ElapsedTime;
            float elapsed = currentTime - lastGetTime;
            if (!hasBlinkThresholdNotified && remainTimeToBlinkStart >= 0f)
            {
                float remainingTime = comboTimeLimit - elapsed;
                if (remainingTime <= remainTimeToBlinkStart)
                {
                    hasBlinkThresholdNotified = true;
                    ComboRemainTimeThresholdReached?.Invoke(Mathf.Max(remainingTime, 0f));
                }
            }

            if (!hasExpired && elapsed > comboTimeLimit)
            {
                hasExpired = true;
                onComboBreak?.Invoke(comboCount);
                comboCount = 0;
                hasBlinkThresholdNotified = false;
            }
        }
    }

    public void SetComboTimeLimit(float timeLimit)
    {
        comboTimeLimit = timeLimit;
    } 

    public void SetRemainTimeToBlinkStart(float remainTime)
    {
        remainTimeToBlinkStart = Mathf.Max(0f, remainTime);
        hasBlinkThresholdNotified = false;
    }

}
