using UnityEngine;
using UnityEngine.UI;

public class GaugeSystem : MonoBehaviour
{
    [SerializeField]
    private Image m_gaugeImage = null;

    [SerializeField]
    private Sprite m_red = null;

    [SerializeField]
    private Sprite m_yellow = null;

    [SerializeField]
    private Sprite m_green = null;

    //()の中身は引数、他のところから数値を得て{}の中で使う
    public void GaugeDown(float current, int max)
    {
        //ImageというコンポーネントのfillAmountを取得して操作する
        m_gaugeImage.fillAmount = current / max;
    }

    public void SetGaugeColor(int color)
    {
        switch (color)
        {
            case 0:
                m_gaugeImage.sprite = m_red;
                break;
            case 1:
                m_gaugeImage.sprite = m_yellow;
                break;
            case 2:
                m_gaugeImage.sprite = m_green;
                break;
        }
    }
}