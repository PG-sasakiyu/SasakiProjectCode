using UnityEngine;

/// <summary>
/// プレイヤーの頭上にソーダゲージUIを表示するクラス
/// 
/// 【引継ぎ用説明】
/// ShowPictureOnPlayerと同様に、プレイヤーのワールド座標を
/// スクリーン座標に変換して、UI（ソーダゲージ）を表示し続ける
/// 
/// 【IStartTaskインターフェース】
/// StartOrder = 4で実行優先度は高い
/// OnGameStart()でPlayerStateを取得・初期化
/// </summary>
public class SodaGaugeShow : MonoBehaviour, IStartTask
{
    private PlayerState m_playerState;
    private Transform m_playerTransform;
    [SerializeField]
    private GameObject m_sodaGaugeUI;
    [SerializeField]
    private RectTransform m_sodaGaugeRectTransform;
    [SerializeField]
    private Vector2 m_offset = new Vector2(0, 50); // プレイヤーからのオフセット（ピクセル単位）
    [SerializeField]
    private float m_smoothSpeed = 10f;

    private Camera m_mainCamera;
    private Vector3 m_targetPosition;
    private bool m_isFirstActive = true;

    public int StartOrder => 4;

    public void OnStartTask(GameObject context)
    {
        OnGameStart();
    }

    public void OnGameStart()
    {

        m_playerState = FindFirstObjectByType<PlayerState>();
        if (m_playerState == null)
        {
            Debug.LogError("PlayerState component not found in the scene.");
            return;
        }

        m_playerTransform = m_playerState.transform;
        m_mainCamera = Camera.main;

        //if (m_sodaGaugeUI != null && m_sodaGaugeRectTransform == null)
        //{
        //    m_sodaGaugeRectTransform = m_sodaGaugeUI.GetComponent<RectTransform>();
        //}
        
        //if (m_sodaGaugeRectTransform != null && m_playerTransform != null && m_mainCamera != null)
        //{
        //    Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(m_playerTransform.position);
        //    m_targetPosition = screenPosition + new Vector3(m_offset.x, m_offset.y, 0);
        //    m_sodaGaugeRectTransform.position = m_targetPosition;
        //}
    }

    private void Update()
    {
        ControlSodaGaugeShow();
        //CorrectUIRectTransform();
    }

    private void LateUpdate()
    {
        
    }

    private void ControlSodaGaugeShow()
    {
        if (m_playerState == null || m_sodaGaugeUI == null)
        {
            return;
        }
        
        bool shouldShow = m_playerState.SodaCharge > 0;
        
        if (shouldShow && !m_sodaGaugeUI.activeSelf)
        {
            m_isFirstActive = true;
        }
        
        m_sodaGaugeUI.SetActive(shouldShow);
    }

    private void CorrectUIRectTransform()
    {
        if (m_sodaGaugeRectTransform == null || m_mainCamera == null || m_playerTransform == null)
        {
            return;
        }

        Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(m_playerTransform.position);
        m_targetPosition = screenPosition + new Vector3(m_offset.x, m_offset.y, 0);
        
        if (m_isFirstActive)
        {
            m_sodaGaugeRectTransform.position = m_targetPosition;
            m_isFirstActive = false;
        }
        else
        {
            m_sodaGaugeRectTransform.position = Vector3.Lerp(m_sodaGaugeRectTransform.position, m_targetPosition, Time.deltaTime * m_smoothSpeed);
        }
    }
}
