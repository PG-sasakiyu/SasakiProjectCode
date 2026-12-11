using UnityEngine;

public class SstScore : MonoBehaviour
{
    [SerializeField]
    private CoinCounterView m_coinCounterView = null;

    [SerializeField]
    private CoinCounter m_coinCounter = null;

    private void FixedUpdate()
    {
        m_coinCounterView.TransToUI(m_coinCounter.TotalScore);
    }
}
