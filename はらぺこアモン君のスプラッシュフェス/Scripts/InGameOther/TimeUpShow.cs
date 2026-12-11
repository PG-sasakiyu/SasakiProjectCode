using UnityEngine;

public class TimeUpShow : MonoBehaviour
{
    [SerializeField]
    private GameObject timeUpObject; // タイムアップ表示オブジェクトへの参照
    
    private bool m_isSubscribed = false;

    private void Start()
    {
        if (timeUpObject != null)
        {
            timeUpObject.SetActive(false); // 開始時は非表示にする
        }
    }

    private void OnEnable()
    {
        if (!m_isSubscribed)
        {
            InGameTimer.TimeUp += OnTimeUp;
            m_isSubscribed = true;
        }
    }

    private void OnDisable()
    {
        if (m_isSubscribed)
        {
            InGameTimer.TimeUp -= OnTimeUp;
            m_isSubscribed = false;
        }
    }

    private void OnTimeUp(bool isTimeUp)
    {
        if (isTimeUp && timeUpObject != null)
        {
            timeUpObject.SetActive(true); // タイムアップ時に表示
        }
    }
}
