using UnityEngine;
using System.Collections;

/// <summary>
/// コンボ終了時のエフェクト（ワールド空間版）
/// 1. コンボ数表示を90度回転
/// 2. スコア数表示を90度回転した状態で表示
/// 3. スコア数表示を90度回転して正規表示
/// </summary>
public class ComboBreakEffect : MonoBehaviour
{
    [SerializeField]
    private GameObject m_comboDisplay;
    
    [SerializeField]
    private GameObject m_scoreDisplay;
    
    [SerializeField]
    private float m_rotationDuration = 0.2f;
    
    [SerializeField]
    private float m_displayDelay = 0.1f;
    
    private ComboCheck m_comboCheck;

    public void Initialize(ComboCheck comboCheck)
    {
        m_comboCheck = comboCheck;
    }

    private void OnEnable()
    {
        if (m_comboCheck != null)
        {
            // ComboCheckのonComboBreakに登録する想定
        }
    }

    public void PlayBreakEffect(int finalComboCount)
    {
        StartCoroutine(BreakEffectSequence(finalComboCount));
    }

    private IEnumerator BreakEffectSequence(int finalComboCount)
    {
        if (m_comboDisplay == null || m_scoreDisplay == null)
        {
            yield break;
        }

        yield return StartCoroutine(RotateObject(m_comboDisplay.transform, 0f, 90f));
        
        yield return new WaitForSeconds(m_displayDelay);
        
        m_comboDisplay.SetActive(false);
        m_scoreDisplay.SetActive(true);
        m_scoreDisplay.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        
        yield return StartCoroutine(RotateObject(m_scoreDisplay.transform, 90f, 0f));
        
        yield return new WaitForSeconds(1f);
        
        m_scoreDisplay.SetActive(false);
        m_comboDisplay.SetActive(false);
    }

    private IEnumerator RotateObject(Transform target, float startAngle, float endAngle)
    {
        float elapsed = 0f;
        
        while (elapsed < m_rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / m_rotationDuration;
            float angle = Mathf.Lerp(startAngle, endAngle, t);
            target.rotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }
        
        target.rotation = Quaternion.Euler(0f, 0f, endAngle);
    }
}
