using UnityEngine;

public class PlayerObjectFader : MonoBehaviour
{
    [SerializeField]
    private Transform m_cameraPos = null;

    [SerializeField]
    private Renderer[] m_renderer = new Renderer[m_faderObjectCount];

    private MaterialPropertyBlock m_mbp = null;

    [SerializeField]
    private Transform m_playerPos = null;

    [SerializeField]
    private float m_faderTime = 1.0f;
    private float[] m_faderCountTimer = new float[m_faderObjectCount];
    private bool[] m_isFadering = new bool[m_faderObjectCount];

    private bool m_isInitialize = false;

    private static readonly int m_faderObjectCount = 1;

    public void Initialize(Transform tramsform)
    {
        m_playerPos = tramsform;

        m_mbp = new MaterialPropertyBlock();
        m_isInitialize = true;
    }

    private void Update()
    {
        if (!m_isInitialize)
        {
            return;
        }
        SerchOnRay();

        ResetObject();
    }

    //Rayを飛ばしてオブジェクトの判定
    private void SerchOnRay()
    {
        
        Vector3 dir = (m_playerPos.position - m_cameraPos.position).normalized;

        RaycastHit hit;
        Debug.DrawRay(m_cameraPos.position, dir * 20.0f);
        if (Physics.Raycast(m_cameraPos.position, dir * 20.0f, out hit))
        {
            for (int i = 0; i < m_faderObjectCount; i++)
            {
                if (hit.transform == m_renderer[i].transform)
                {
                    FadeObject(i);
                }
                if(hit.transform != m_renderer[i].transform)
                {
                    m_isFadering[i] = false;
                }
            }
        }


    }

    private void FadeObject(int i)
    {
        if (m_faderCountTimer[i] >= -1)
        {
            m_isFadering[i] = true;
            m_faderCountTimer[i] -= Time.deltaTime * m_faderTime;
            m_renderer[i].GetPropertyBlock(m_mbp);
            m_mbp.SetFloat("_Tweak_transparency", m_faderCountTimer[i]);
            m_renderer[i].SetPropertyBlock(m_mbp);
        }
    }

    private void ResetObject()
    {
        for (int i = 0; i < m_faderObjectCount; i++)
        {
            if (m_isFadering[i])
            {
                return;
            }

            if(m_faderCountTimer[i] < 0)
            {
                m_faderCountTimer[i] += Time.deltaTime * m_faderTime;
                m_renderer[i].GetPropertyBlock(m_mbp);
                m_mbp.SetFloat("_Tweak_transparency", m_faderCountTimer[i]);
                m_renderer[i].SetPropertyBlock(m_mbp);
            }
            else
            {
                m_faderCountTimer[i] = 0;
            }
        }
    }
}
