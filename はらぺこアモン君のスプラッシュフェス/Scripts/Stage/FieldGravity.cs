using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// フィールド内のRigidbodyに水の抵抗力を適用するクラス
/// 
/// 【処理内容】
/// v' = v - (v * resistance) という式で速度減衰
/// resistanceが大きいほど早く減速します
/// </summary>
public class FieldGravity : MonoBehaviour, IStartTask
{
    [SerializeField]
    private StageData m_stageData = null;

    [SerializeField]
    private float m_plyaerGravityScale = 1.0f;

    [SerializeField]
    private PlayerManager m_playerManager = null;

    [SerializeField]
    private Rigidbody m_playerRigid = null;

    // シーン内の全Rigidbodyのリスト
    List<Rigidbody> m_rigidbodys;

    public int StartOrder => 2;

    public void OnStartTask(GameObject context)
    {
        OnGameStart();
    }

    /// <summary>
    /// ゲーム開始時の初期化処理
    /// </summary>
    public void OnGameStart()
    {
        m_playerRigid = m_playerManager.Player.GetComponent<Rigidbody>();

        //m_rigidbodys = new List<Rigidbody>(FindObjectsByType<Rigidbody>(FindObjectsSortMode.None));
    }

    /// <summary>
    /// </summary>
    private void FixedUpdate()
    {
        VelocityResistance();
    }

    /// <summary>
    /// 水中のような動きを実現
    /// </summary>
    private void VelocityResistance()
    {
        if(m_playerRigid != null)
        {
            Vector3 resistance = m_playerRigid.linearVelocity * m_stageData.WaterResistance;
            if( resistance.y < 0.0f)
            {
                resistance = new Vector3(resistance.x, resistance.y * m_plyaerGravityScale, resistance.z);
            }
            
           
            m_playerRigid.AddForce(-resistance, ForceMode.Acceleration);
        }
    }
}
