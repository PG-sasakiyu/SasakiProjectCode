using UnityEngine;

/// <summary>
/// レベルに応じた進化オブジェクトの表示状態制御
/// </summary>
public class EVOController : MonoBehaviour
{
    [SerializeField]
    private Transform m_lv1EVOObj = null;

    [SerializeField]
    private Transform m_lv2EVOObj = null;

    [SerializeField]
    private Transform m_EVOObj = null;

    //レベル変動検知用キャッシュ
    private int m_lastLevel = -1;

    /// <summary>
    /// レベルの変動検知と表示の更新
    /// </summary>
    private void FixedUpdate()
    {
        int currentLevel = CoinCounter.Instance.CurrentLevel;

        if (currentLevel != m_lastLevel)
        {
            m_lastLevel = currentLevel;
            UpdateEvolutionObjects(currentLevel);
        }
    }

    /// <summary>
    /// 現在のレベルに基づく各オブジェクトのアクティブ状態切り替え
    /// </summary>
    private void UpdateEvolutionObjects(int level)
    {
        m_lv1EVOObj.gameObject.SetActive(level == 0);
        m_lv2EVOObj.gameObject.SetActive(level == 1);

        //レベル0または1の場合のみ共通オブジェクトを表示
        m_EVOObj.gameObject.SetActive(level == 0 || level == 1);
    }
}