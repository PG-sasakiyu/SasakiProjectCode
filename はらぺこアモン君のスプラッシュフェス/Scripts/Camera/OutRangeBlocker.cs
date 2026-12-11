using UnityEngine;
using System.Linq;

public class OutRangeBlocker : MonoBehaviour
{
    [SerializeField]
    private Camera mainCamera;

    [SerializeField]
    private CameraSetting maincameraSetting;

    private Transform[] playerTransform;

    public void BlockerInitialize() 
    {
        playerTransform = GameObject.FindGameObjectsWithTag("Player").Select(p => p.transform).ToArray();

    }

    public void PlayerBlock()
    {
        //カメラの範囲外にプレイヤーが出ないようにする
        if (playerTransform == null || playerTransform.Length == 0) return;
        foreach (var player in playerTransform)
        {
            Vector3 playerPos = player.position;
            Vector3 cameraPos = mainCamera.transform.position;
            float halfHeight = mainCamera.orthographicSize;
            float halfWidth = halfHeight * mainCamera.aspect;
            float minX = cameraPos.x - halfWidth + maincameraSetting.Margin;
            float maxX = cameraPos.x + halfWidth - maincameraSetting.Margin;
            float clampedX = Mathf.Clamp(playerPos.x, minX, maxX);
            player.position = new Vector3(clampedX, playerPos.y, playerPos.z);
        }
    }
}
