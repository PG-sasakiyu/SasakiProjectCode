using System.Collections.Generic;
using UnityEngine;

public class PlayerScale : MonoBehaviour
{
    [SerializeField]
    private List<Transform> m_playerObject = new List<Transform>();

    [SerializeField]
    private SphereCollider m_playerCollider = null;

    [SerializeField]
    private PlayerData m_playerData = null;

    public void ChangeScale(int level)
    {
        for(int i = 0; i < m_playerObject.Count; i++)
        {
            if(m_playerObject[i] != null)
            {
                m_playerObject[i].localScale = m_playerObject[i].localScale * m_playerData.Players.ObjectScale[level];
            }
        }
        m_playerCollider.radius = m_playerCollider.radius * m_playerData.Players.ObjectScale[level];
    }
}
