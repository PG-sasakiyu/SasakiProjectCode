using UnityEngine;

public class ItemCounter : MonoBehaviour
{
    [SerializeField] private int itemCount = 0;
    [SerializeField] private int maxCount = 10;
    [SerializeField] private ItemCountUI ui;

    public void AddItem()
    {
        if (itemCount >= maxCount) return;

        itemCount++;
        ui.UpdateCount(itemCount);

        if (itemCount == maxCount)
        {
            Debug.Log("10ŒÂ’B¬I");
            // •ÇoŒ» / UIØ‚è‘Ö‚¦‚È‚Ç
        }
    }
}