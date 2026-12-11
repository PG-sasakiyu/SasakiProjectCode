using System.Collections;
using UnityEngine;

public class PlayerChanger : MonoBehaviour
{
    [SerializeField]
    private SkinnedMeshRenderer[] m_playerBody = new SkinnedMeshRenderer[m_currentIndex];

    [SerializeField]
    private SkinnedMeshRenderer[] m_playerShell = new SkinnedMeshRenderer[m_currentIndex];

    [SerializeField]
    private Transform[] m_playerEffect = new Transform[m_currentIndex]; 

    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private PlayerState m_playerState = null;

    [SerializeField]
    private PlayerScale m_playerScale = null;
    private Vector3 m_playerPos = Vector3.zero;

    private static readonly int m_currentIndex = 2;

    private int m_nowIndex = 0;

    private bool m_isChangeing = false;

    private void Update()
    {
        if (m_nowIndex >= m_currentIndex)
        {
            return;
        }
        if (m_playerState.PlayerChangerLevel > m_nowIndex)
        {
            ChangePlayerModel();
            StartCoroutine(PlayEffect());
            m_isChangeing = true;
            m_playerPos = this.transform.position;
        }

        if (m_isChangeing)
        {
           this.transform.position = m_playerPos;
        }
    }

    IEnumerator PlayEffect()
    {
        m_playerState.SetCanMove(false);
        m_playerState.SetRotation();
        this.transform.rotation = Quaternion.identity;
        var player = Instantiate(m_playerEffect[m_nowIndex - 1].gameObject, this.transform);

        

        if (this.transform.localScale.z < 0.0f)
        {
            player.transform.localScale = new Vector3(player.transform.localScale.x, player.transform.localScale.y, -player.transform.localScale.z);
        }
        player.transform.rotation = Quaternion.identity;

        yield return new WaitForSeconds(1.5f);
        
        m_playerState.SetCanMove(true);
        m_isChangeing = false;
        m_playerBody[m_nowIndex].enabled = true;
        m_playerShell[m_nowIndex].enabled = true;
        Destroy(player.gameObject);

        yield return null;
    }

    public void ChangePlayerModel()
    {
        if(m_nowIndex < m_currentIndex)
        {
            m_playerBody[m_nowIndex].enabled = false;
            m_playerShell[m_nowIndex].enabled = false;
            m_playerScale.ChangeScale(m_nowIndex);
            m_nowIndex++;

        }
    }
}
