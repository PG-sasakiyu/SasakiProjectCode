using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private PlayerGenerater m_playerGenerater = null;

    [SerializeField]
    private Transform m_playerobject = null;

    [SerializeField]
    private bool m_isCanMove = false;

    private PlayerState m_state = null;

    public static readonly int PlayerMax = 1;

    public Transform Player {  get { return m_playerobject; } }


    /// <summary>
    /// プレイヤーオブジェクトの保存
    /// </summary>
    /// <param name="player">プレイヤー自身</param>
    /// <param name="playerNum">コントローラ番号</param>
    public void SetPlayerobject(Transform player)
    {
        m_playerobject = player;
        m_state = m_playerobject.GetComponent<PlayerState>();
        m_state.SetCanMove(m_isCanMove);
    }

    public void SetPlayerMove(bool set)
    {
        m_state.SetCanMove(set);
    }

    /// <summary>
    /// プレイヤー番号を取得します
    /// </summary>
    /// <param name="player">プレイヤー自身</param>
    /// <returns>プレイヤー番号</returns>
    //public int GetPlayerNumber(Transform player)
    //{
    //    for (int i = 0; i < PlayerMax; i++) 
    //    {
    //        if(player == m_playerobject[i])
    //        {
    //            return i;
    //        }
    //    }
    //    return 0;
    //}

    //public PlayerRide GetPlayerTransform(int playerNum)
    //{
    //    if(playerNum == 0)
    //    {
    //        return m_playerobject[1];
    //    }
    //    else
    //    {
    //        return m_playerobject[0];
    //    }
    //}
}
