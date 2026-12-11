using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerGenerater : MonoBehaviour, IStartTask
{
    [SerializeField]
    private Transform m_playerPrefab = null;

    [SerializeField]
    private PlayerData m_playerData = null;

    [SerializeField]
    private PlayerManager m_playerManager = null;

    [SerializeField]
    private CoinCounter m_coinCounter = null;

    [SerializeField]
    private TextureSetting playerTexture;

    [SerializeField]
    private SodaGauge m_sodaGauge = null;

    [SerializeField]
    private PlayerObjectFader m_playerObjectFader = null;

    private List<Joycon> joycons;

    private int m_playerIndex = 0;

    public int StartOrder => 0;

    public void OnStartTask(GameObject context)
    {
        OnGameStart();
    }

    public void OnGameStart()
    {
        joycons = JoyconManager.Instance.j;
        if (joycons.Count <= 0)
        {
            m_playerIndex = 1;
        }
        else
        {
            m_playerIndex = joycons.Count;
        }

        GeneratePlayer();
    }

    /// <summary>
    /// プレイヤーPrefabを生成します。
    /// </summary>
    public void GeneratePlayer()
    {
        for (int i = 0; i < m_playerIndex; i++)
        {
            var player = Instantiate(m_playerPrefab, m_playerData.Players.StartPos, Quaternion.identity, this.transform);
            TextureSet(player, i);
            m_playerManager.SetPlayerobject(player);

            //透過シェーダー用の設定
            if (m_playerObjectFader != null)
            {
                m_playerObjectFader.Initialize(player);
            }

            var state = player.GetComponentInChildren<PlayerState>();

            //ゲージUIの設定
            if (m_sodaGauge != null)
            {
                if (state != null)
                {
                    m_sodaGauge.SetPlayerState(state);
                }
            }

        }
    }

    public void TextureSet(Transform player, int playerID)
    {
        // 孫オブジェクトを検索し、Rendererを直接取得してテクスチャを設定
        foreach (var grandChild in player
            .Cast<Transform>()
            .SelectMany(child => child.Cast<Transform>()))
        {
            var renderer = grandChild.GetComponent<Renderer>();
            if (renderer != null && playerTexture != null)
            {
                var mat = playerTexture.GetTexture(playerID);
                if (mat != null)
                {
                    renderer.material.mainTexture = mat.mainTexture;
                }
                else
                {
                    Debug.LogWarning($"Material is null for playerID: {playerID}");
                }
            }
        }
    }
}
