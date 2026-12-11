using UnityEngine;
using UnityEngine.UI;

public class ItemCountUI : MonoBehaviour
{
    [SerializeField] private Image countImage;
    [SerializeField] private Sprite[] numberSprites; // 0〜10

    public void UpdateCount(int count)
    {
        count = Mathf.Clamp(count, 0, numberSprites.Length - 1);
        countImage.sprite = numberSprites[count];
    }
}