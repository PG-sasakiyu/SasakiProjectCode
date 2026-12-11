using TMPro;
using UnityEngine;

public class PlayerXPosition3DText : MonoBehaviour
{
    [SerializeField] Transform player;   // プレイヤー
    [SerializeField] Vector3 offset = new Vector3(0, 2f, 0);

    TextMeshPro text;

    void Awake()
    {
        text = GetComponent<TextMeshPro>();
    }

    void Update()
    {
        if (player == null) return;

        // プレイヤーの頭上に追従
        transform.position = player.position + offset;

        // X座標表示
        float x = player.position.x;
        text.text = $"{x:F2}M";
    }
}