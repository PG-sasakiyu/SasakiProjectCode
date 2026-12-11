using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 複数桁の数字を表示するクラス（ワールド空間版）
/// 桁数を動的に変更し、各桁のDigitDisplayを管理
/// </summary>
public class MultiDigitNumberDisplay : MonoBehaviour
{
    [SerializeField]
    private GameObject m_digitPrefab;
    
    [SerializeField]
    private Transform m_digitContainer;
    
    [SerializeField]
    [Tooltip("桁間隔（ワールド単位）")]
    private float m_digitSpacing = 0.3f;
    
    [SerializeField]
    private ComboUIObjectData m_comboUIData;
    
    [SerializeField]
    private bool m_rightToLeft = true;
    
    [SerializeField]
    [Tooltip("数字変更時に自動でアニメーション再生")]
    private bool m_autoPlayAnimation = true;
    
    private List<DigitDisplay> m_digitDisplays = new List<DigitDisplay>();
    private int m_currentNumber = -1;

    private void Awake()
    {
        if (m_digitContainer == null)
        {
            m_digitContainer = transform;
        }
    }

    /// <summary>
    /// ComboUIObjectDataを設定（外部から呼び出し可能）
    /// </summary>
    public void SetComboUIData(ComboUIObjectData comboUIData)
    {
        m_comboUIData = comboUIData;
        
        foreach (var digit in m_digitDisplays)
        {
            if (digit != null && m_comboUIData != null)
            {
                digit.Initialize(m_comboUIData.DigitSprites);
            }
        }
    }

    /// <summary>
    /// 数字を表示
    /// </summary>
    public void SetNumber(int number, bool playAnimation = false)
    {
        if (number < 0)
        {
            number = 0;
        }

        m_currentNumber = number;
        
        string numberStr = number.ToString();
        int digitCount = numberStr.Length;
        
        EnsureDigitCount(digitCount);
        
        for (int i = 0; i < digitCount; i++)
        {
            int digit = int.Parse(numberStr[i].ToString());
            
            if (playAnimation || m_autoPlayAnimation)
            {
                PlayDigitAnimation(i, digit, false);
            }
            else
            {
                m_digitDisplays[i].SetDigit(digit);
            }
            
            m_digitDisplays[i].SetActive(true);
        }
        
        for (int i = digitCount; i < m_digitDisplays.Count; i++)
        {
            m_digitDisplays[i].SetActive(false);
        }
        
        UpdateDigitPositions(digitCount);
    }

    /// <summary>
    /// 指定した桁のアニメーションを再生
    /// </summary>
    public void PlayDigitAnimation(int digitIndex, int digitValue, bool loop = false)
    {
        if (digitIndex < 0 || digitIndex >= m_digitDisplays.Count)
        {
            return;
        }

        if (m_comboUIData == null || m_comboUIData.DigitAnimSprites.Count < 10)
        {
            return;
        }

        if (digitValue < 0 || digitValue >= m_comboUIData.DigitAnimSprites.Count)
        {
            return;
        }

        var animSprites = m_comboUIData.DigitAnimSprites[digitValue];
        if (animSprites != null && animSprites.items != null && animSprites.items.Length > 0)
        {
            m_digitDisplays[digitIndex].PlayDigitAnimation(animSprites.items, loop);
        }
    }

    /// <summary>
    /// 全桁のアニメーションを再生
    /// </summary>
    public void PlayAllDigitsAnimation(int number, bool loop = false)
    {
        SetNumber(number, true);
    }

    /// <summary>
    /// 点滅アニメーションを再生
    /// </summary>
    public void PlayBlinkAnimation(int number, bool loop = true)
    {
        if (m_comboUIData == null || m_comboUIData.DigitBlinkSprites.Count < 10)
        {
            return;
        }

        string numberStr = number.ToString();
        int digitCount = numberStr.Length;
        
        EnsureDigitCount(digitCount);
        
        for (int i = 0; i < digitCount; i++)
        {
            int digit = int.Parse(numberStr[i].ToString());
            
            if (digit >= 0 && digit < m_comboUIData.DigitBlinkSprites.Count)
            {
                var blinkSprites = m_comboUIData.DigitBlinkSprites[digit];
                if (blinkSprites != null && blinkSprites.items != null && blinkSprites.items.Length > 0)
                {
                    m_digitDisplays[i].PlayDigitAnimation(blinkSprites.items, loop);
                }
            }
            
            m_digitDisplays[i].SetActive(true);
        }
        
        UpdateDigitPositions(digitCount);
    }

    /// <summary>
    /// アニメーションを停止
    /// </summary>
    public void StopAnimation()
    {
        foreach (var digit in m_digitDisplays)
        {
            digit.StopAnimation();
        }
    }

    /// <summary>
    /// 必要な桁数のDigitDisplayを確保
    /// </summary>
    private void EnsureDigitCount(int count)
    {
        while (m_digitDisplays.Count < count)
        {
            CreateDigitDisplay();
        }
    }

    /// <summary>
    /// DigitDisplayを生成
    /// </summary>
    private void CreateDigitDisplay()
    {
        GameObject digitObj = null;
        
        if (m_digitPrefab != null)
        {
            digitObj = Instantiate(m_digitPrefab, m_digitContainer);
        }
        else
        {
            digitObj = new GameObject($"Digit_{m_digitDisplays.Count}");
            digitObj.transform.SetParent(m_digitContainer);
            digitObj.AddComponent<SpriteRenderer>();
            digitObj.AddComponent<SpriteAnimator>();
            digitObj.AddComponent<DigitDisplay>();
        }
        
        DigitDisplay digitDisplay = digitObj.GetComponent<DigitDisplay>();
        if (digitDisplay != null && m_comboUIData != null)
        {
            digitDisplay.Initialize(m_comboUIData.DigitSprites);
        }
        
        m_digitDisplays.Add(digitDisplay);
    }

    /// <summary>
    /// 各桁の位置を更新（ワールド座標）
    /// </summary>
    private void UpdateDigitPositions(int activeCount)
    {
        float totalWidth = (activeCount - 1) * m_digitSpacing;
        float startX = -totalWidth / 2f;
        
        for (int i = 0; i < activeCount; i++)
        {
            Transform digitTransform = m_digitDisplays[i].transform;
            if (digitTransform != null)
            {
                float xPos = startX + i * m_digitSpacing;
                Vector3 localPos = digitTransform.localPosition;
                localPos.x = xPos;
                digitTransform.localPosition = localPos;
            }
        }
    }

    /// <summary>
    /// すべての桁をクリア
    /// </summary>
    public void Clear()
    {
        foreach (var digit in m_digitDisplays)
        {
            digit.SetActive(false);
        }
    }

    /// <summary>
    /// 表示中の全ての桁を回転させる
    /// </summary>
    public IEnumerator RotateAllDigits(float fromAngle, float toAngle, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float currentAngle = Mathf.Lerp(fromAngle, toAngle, t);
            
            foreach (var digit in m_digitDisplays)
            {
                if (digit.gameObject.activeSelf)
                {
                    digit.transform.localRotation = Quaternion.Euler(currentAngle, 0f, 0f);
                }
            }
            
            yield return null;
        }
        
        foreach (var digit in m_digitDisplays)
        {
            if (digit.gameObject.activeSelf)
            {
                digit.transform.localRotation = Quaternion.Euler(toAngle, 0f, 0f);
            }
        }
    }

    /// <summary>
    /// 表示中の全ての桁の回転をリセット
    /// </summary>
    public void ResetRotation()
    {
        foreach (var digit in m_digitDisplays)
        {
            if (digit.gameObject.activeSelf)
            {
                digit.transform.localRotation = Quaternion.identity;
            }
        }
    }

    public int CurrentNumber => m_currentNumber;
}
