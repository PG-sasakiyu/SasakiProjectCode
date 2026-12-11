using System;
using UnityEngine;

public class BigItemEventManager : MonoBehaviour
{
    public static BigItemEventManager Instance { get; private set; }

    // 大アイテム取得イベント（引数は itemId）
    public event Action<int> OnBigItemCollected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Destroy(this) ではなく gameObject を破棄
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// 大アイテム取得イベントを発行
    /// </summary>
    public void RaiseBigItemCollected(int itemId)
    {
        Debug.Log($"BigItemEventManager: RaiseBigItemCollected 呼び出し itemId={itemId}");
        OnBigItemCollected?.Invoke(itemId);
    }
}
