using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// プレイヤーが進化した際にオブジェクトをカメラの前に出すscript
/// </summary>

public class SpawnObject : MonoBehaviour
{
    [SerializeField]
    private GameObject objectToSpawn; // 生成したいオブジェクト
    [SerializeField]
    private float distance = 0.0f;    // カメラからの距離
    [SerializeField]
    private Vector3 offset = Vector3.zero;

    private int m_selfLevel = 0;
    private bool m_isSpawned_Noamal = false;
    private bool m_isSpawned_Strong = false;

    private void OnEnable()
    {
        CoinCounter.LevelUpEvent += OnLevelUp;
    }
    private void OnLevelUp(int level)
    {
        m_selfLevel = level;
    }

    private void Update()
    {
        // レベルが2になったときに一度だけオブジェクトを生成
        if (m_selfLevel == 2) 
        {   m_isSpawned_Noamal = true;
            Spawn();
        }
        // レベルが3になったときに一度だけオブジェクトを生成
        else if (m_selfLevel == 3 && !m_isSpawned_Noamal)
        {
            m_isSpawned_Strong = true;
            Spawn();
        }

    }

    private void Spawn()
    {
        // メインカメラの参照
        Transform cameraTransform = Camera.main.transform;

        // オブジェクトを生成
        GameObject obj =  Instantiate(objectToSpawn, cameraTransform.position + offset, cameraTransform.rotation);
    }
}
