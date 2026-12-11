using UnityEngine;
using UnityEngine.InputSystem;

public class EatFishCount : MonoBehaviour
{
    [SerializeField] private ItemCounter counter;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            counter.AddItem();
            other.gameObject.SetActive(false); // or Destroy
        }
    }
}