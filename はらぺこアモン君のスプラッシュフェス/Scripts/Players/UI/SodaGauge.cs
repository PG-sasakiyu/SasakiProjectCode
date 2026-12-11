using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// プレイヤーのソーダチャージゲージを表示・管理するクラス
/// 
/// 【引継ぎ用説明】
/// PlayerStateのSodaChargeを監視し、ゲージUIに反映させます
/// MaxGaugeと現在のチャージ量から割合を計算してGaugeSystemに通知
/// </summary>
public class SodaGauge : MonoBehaviour
{
    [SerializeField]
    int maxGauge       = 0;
    [SerializeField]
    float currentGauge = 0;
    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private GaugeSystem m_gaugeSystem = null;

    private PlayerState m_playerState = null;

    GameObject textObj;
    GameObject gaugeSystem;
    Text text;

    void Start()
    {
        textObj     = GameObject.Find("Text");
        gaugeSystem = GameObject.Find("HPSystem");
    }

    void Update()
    {
        m_gaugeSystem.GaugeDown(currentGauge, maxGauge);
    }

    void FixedUpdate()
    {
        if (0 <= currentGauge)
        {
            currentGauge = maxGauge - Time.time * 10;
        }

        var playerSoda = m_playerState.SodaCharge / m_playerData.Soda.ChargeMax;
        currentGauge = playerSoda * maxGauge;

        if (m_playerState.SodaCharge < m_playerData.Soda.ChargeNormal)
        {
            m_gaugeSystem.SetGaugeColor(0);
        }
        else if (m_playerState.SodaCharge < m_playerData.Soda.ChargeMax)
        {
            m_gaugeSystem.SetGaugeColor(1);
        }
        else
        {
            m_gaugeSystem.SetGaugeColor(2);
        }
    }

    public void SetPlayerState(PlayerState player)
    {
        m_playerState = player;
    }
}
