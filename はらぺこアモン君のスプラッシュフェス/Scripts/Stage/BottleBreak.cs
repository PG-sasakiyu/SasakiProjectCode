using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;

public class BottleBreak : MonoBehaviour
{
    [SerializeField]
    private float TestShakeCount;

    [SerializeField]
    private Animator animator;

    private Transform playerTransform;

    private bool isPlayerInside = false;
    void Update()
    {
        if (TestShakeCount >= 20)
        {
            Destroy(gameObject);
        }
        if (isPlayerInside == true && playerTransform != null)
        {
            playerTransform.position = this.transform.position;
        }
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            //ジョイコンを振ったことを検知
            TestShakeCount++;
            animator.SetBool("binAnime", true);
            Debug.Log("シェイク！");
        }
        if (isPlayerInside && playerTransform != null)
        {
            playerTransform.position = transform.position;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInside = true;
            playerTransform = collision.transform;
            Debug.Log("プレイヤーが瓶に入りました");
            //animator.SetBool("binAnime", true);
        }
    }
}
