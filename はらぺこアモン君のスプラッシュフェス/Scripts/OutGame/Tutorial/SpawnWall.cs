using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 壁を生成するだけのスクリプト
/// </summary>
public class SpawnWall : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> m_wallPrefab = new List<GameObject>();   // 生成する壁Prefab

    [SerializeField]
    private Transform m_spawnPoint;    // 生成位置

    private bool m_hasSpawned = false; // 二重生成防止

    public void ActiveWall()
    {
        if (m_hasSpawned) return;

        for (int i = 0; i < m_wallPrefab.Count; i++)
        {
            m_wallPrefab[i].SetActive(true);
        }
        m_hasSpawned = true;
    }
}