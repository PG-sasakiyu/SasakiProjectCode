using System;
using UnityEngine;

public class BigItemMnager : MonoBehaviour
{
    [SerializeField] private int totalBigItems; // ゲーム全体の大アイテム数
    private bool[] collectedFlags;              // 取得状況を管理する配列

    public static BigItemMnager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        collectedFlags = new bool[totalBigItems];
    }

    private void OnEnable()
    {
        if (BigItemEventManager.Instance != null)
        {
            BigItemEventManager.Instance.OnBigItemCollected += HandleBigItemCollected;
        }
    }

    private void OnDisable()
    {
        if (BigItemEventManager.Instance != null)
        {
            BigItemEventManager.Instance.OnBigItemCollected -= HandleBigItemCollected;
        }
    }

    private void HandleBigItemCollected(int itemId)
    {
        if (itemId >= 0 && itemId < collectedFlags.Length)
        {
            collectedFlags[itemId] = true;
            Debug.Log($"BigItemMnager: アイテム (ID {itemId}) の取得フラグをオンにしました");
        }
        else
        {
            Debug.LogWarning($"BigItemMnager: 無効なインデックス指定 (itemId={itemId})");
        }
    }

    public bool IsCollected(int itemId) =>
        itemId >= 0 && itemId < collectedFlags.Length && collectedFlags[itemId];

    public bool AreAllCollected()
    {
        foreach (bool flag in collectedFlags)
        {
            if (!flag) return false;
        }
        return true;
    }

    public int GetCollectedCount()
    {
        int count = 0;
        foreach (bool flag in collectedFlags)
        {
            if (flag) count++;
        }
        return count;
    }

}


