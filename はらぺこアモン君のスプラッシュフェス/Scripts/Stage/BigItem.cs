using UnityEngine;

public class BigItem : MonoBehaviour
{
    [SerializeField] private int itemId; // このアイテムのID

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // イベント通知
            BigItemEventManager.Instance?.RaiseBigItemCollected(itemId);

            // 取得後は非表示や破棄
            gameObject.SetActive(false);
        }
    }
}
