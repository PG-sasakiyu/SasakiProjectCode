using UnityEngine;

public class PushAnimation : MonoBehaviour
{
    [SerializeField]
    private RectTransform image = null;
    [SerializeField]
    private Vector2 imageScale = new Vector2(1.0f, 1.0f);
    [SerializeField]
    private float imageChangeTime = 0.1f;

    private Vector2 maxImageCount = new Vector2(0.0f, 0.0f);
    private Vector2 currentImageCount = new Vector2(0, 0);
    private float timer = 0.0f;
    private bool isAnimating = false;
    private void Start()
    {
        maxImageCount = new Vector2(image.rect.width / imageScale.x,image.rect.height / imageScale.y);
        StartAnimation();
    }

    private void Update()
    {
        if (isAnimating)
        {
            timer += Time.deltaTime;
            if (timer >= imageChangeTime)
            {
                ImageMove();
                timer = 0.0f;
            }
        }
    }

    private void ImageMove()
    {
        image.anchoredPosition = new Vector2((imageScale.x * currentImageCount.x) * -1, imageScale.y * currentImageCount.y);
        currentImageCount.x++;
        if (currentImageCount.x >= maxImageCount.x)
        {
            currentImageCount.x = 0;
            currentImageCount.y++;
            if (currentImageCount.y >= maxImageCount.y)
            {
                currentImageCount.y = 0;
            }
        }
    }

    public void StartAnimation()
    {
        isAnimating = true;
    }
    public void StopAnimation()
    {
        isAnimating = false;
        currentImageCount = new Vector2(0, 0);
        timer = 0.0f;
    }
}