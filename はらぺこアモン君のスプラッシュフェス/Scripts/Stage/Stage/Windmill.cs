using UnityEngine;

public class Windmill : MonoBehaviour
{
    private bool isTouchingWater = false;
    private bool isWindmillActive = false;
    private bool isInGracePeriod = false;

    [SerializeField] public Vector3 rotationSpeed = new Vector3(0, 100, 0);
    [SerializeField] public float isGracePeriod = 2.0f;
    private float graceTimer = 0.0f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Soda"))
        {
            isTouchingWater = true;
            isWindmillActive = true;
            isInGracePeriod = false;
            graceTimer = isGracePeriod;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Soda"))
        {
            isTouchingWater = false;
            isInGracePeriod = true;
            graceTimer = isGracePeriod;
        }
    }

    void Update()
    {
        if (isTouchingWater)
        {
            isWindmillActive = true;
            isInGracePeriod = false;
            graceTimer = isGracePeriod;
        }
        else if (isInGracePeriod)
        {
            graceTimer -= Time.deltaTime;
            if (graceTimer <= 0)
            {
                isWindmillActive = false;
                isInGracePeriod = false;
            }
        }

        if (isWindmillActive || isInGracePeriod)
        {
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }

    // 外部から状態を取得するためのプロパティ
    public bool IsTouchingWater => isTouchingWater;
    public bool IsMoveWindmill => isWindmillActive;
    public bool IsInGracePeriod => isInGracePeriod;
}