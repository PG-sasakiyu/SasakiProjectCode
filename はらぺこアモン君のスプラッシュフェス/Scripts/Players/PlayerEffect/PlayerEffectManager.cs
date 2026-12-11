using UnityEngine;

public class PlayerEffectManager : MonoBehaviour
{
    [SerializeField]
    private PlayerState m_playerState = null;

    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private ParticleSystem[] m_effects = null;

    [SerializeField]
    private float[] m_effectDuration = null;

    private bool[] m_isPlayed = new bool[(int)EffectType.Effects];
    private float[] m_effectTimer = new float[(int)EffectType.Effects];

    public bool[] IsPlayed { get { return m_isPlayed; }  set { m_isPlayed = value; } }

    private Transform[] m_effectTransform = null;


    public enum EffectType
    {
        ChargeDone,
        SodaMaxShot,
        SodaNormalShot,
        WaterSplash,
        HitWall,
        Effects,
    }

    private void Start()
    {
        for (int i = 0; i < (int)EffectType.Effects; i++)
        {
            m_effects[i].Stop();
            m_isPlayed[i] = false;
        }
    }


    private void Update()
    {
        CountEffectTimer();
        EffectRotationController();
    }

    /// <summary>
    /// 引数のエフェクトを再生します
    /// </summary>
    /// <param name="effectType">エフェクト名</param>
    public void PlayOneEffect(EffectType effectType)
    {
        if (!m_effects[(int)effectType].isPlaying && !m_isPlayed[(int)effectType])
        {
            m_effectTimer[(int)effectType] = 0.0f;
            m_isPlayed[(int)effectType] = true;
            m_effects[(int)effectType].Play();
        }
    }

    public void PlayEffect(EffectType effectType)
    {
        m_effects[(int)effectType] = Instantiate(m_effects[(int)effectType], this.transform.position,Quaternion.identity);
        m_effects[(int)effectType].Play();
    }

    /// <summary>
    /// エフェクトの持続時間をカウントします
    /// </summary>
    private void CountEffectTimer()
    {
        for (int i = 0; i < (int)EffectType.Effects; i++)
        {
            if (m_isPlayed[i])
            {
                m_effectTimer[i] += Time.deltaTime;
                if (m_effectTimer[i] >= m_effectDuration[i])
                {
                    m_effects[i].Stop();
                    EffectReset(i);
                }
            }
        }
    }

    private void EffectRotationController()
    {
        for (int i = 0; i < (int)EffectType.Effects; i++)
        {
            //if (m_isPlayed[i])
            //{
            //    m_effectTransform[i].transform.position = this.transform.position;
            //}
            //else
            //{
            //    if(m_effectTransform[i] != null)
            //    {
            //        Destroy(m_effectTransform[i]);
            //    }
            //}
        }
    }

    /// <summary>
    /// エフェクトを停止して、再度再生可能にします
    /// </summary>
    /// <param name="effectType">(int)エフェクト名</param>
    public void EffectReset(int effectType)
    {
        m_isPlayed[effectType] = false;
        m_effects[effectType].Stop();
        m_effects[effectType].Clear();
    }
}

