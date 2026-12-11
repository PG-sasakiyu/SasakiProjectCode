using UnityEngine;
using System.Collections;

internal sealed class ComboScoreDisplayAnimationController
{
    private readonly MonoBehaviour m_host;
    private readonly IComboScoreDisplayViewAdapter m_displayView;
    private readonly float m_rotationDuration;
    private readonly float m_scoreDisplayDuration;
    private readonly System.Action<bool> m_setComboActive;

    // オーバーロード: 従来のComboScoreDisplayViewもサポート
    public ComboScoreDisplayAnimationController(MonoBehaviour host, ComboScoreDisplayView displayView, float rotationDuration, float scoreDisplayDuration, System.Action<bool> setComboActive)
        : this(host, displayView.AsAdapter(), rotationDuration, scoreDisplayDuration, setComboActive)
    {
    }

    // 新しいコンストラクタ: アダプター経由
    public ComboScoreDisplayAnimationController(MonoBehaviour host, IComboScoreDisplayViewAdapter displayView, float rotationDuration, float scoreDisplayDuration, System.Action<bool> setComboActive)
    {
        m_host = host;
        m_displayView = displayView;
        m_rotationDuration = rotationDuration;
        m_scoreDisplayDuration = scoreDisplayDuration;
        m_setComboActive = setComboActive;
    }

    public IEnumerator PlayComboBreakSequence(int pooledScore)
    {
        yield return RotateAndHideComboDisplay();
        yield return RotateAndShowScoreDisplay(pooledScore);
        yield return new WaitForSeconds(m_scoreDisplayDuration);

        m_displayView?.HideScoreDisplay();
    }

    private IEnumerator RotateAndHideComboDisplay()
    {
        if (m_displayView == null)
        {
            yield break;
        }

        if (!m_displayView.TryGetComboDigitRotation(0f, 90f, m_rotationDuration, out var digitRoutine))
        {
            yield break;
        }

        Coroutine digitRotation = m_host.StartCoroutine(digitRoutine);

        Coroutine iconRotation = null;
        if (m_displayView.TryGetComboIconRotation(0f, 90f, m_rotationDuration, out var iconRoutine))
        {
            iconRotation = m_host.StartCoroutine(iconRoutine);
        }

        yield return digitRotation;

        if (iconRotation != null)
        {
            yield return iconRotation;
        }

        m_setComboActive?.Invoke(false);
    }

    private IEnumerator RotateAndShowScoreDisplay(int score)
    {
        if (m_displayView == null || !m_displayView.TryShowScoreDisplay(score))
        {
            yield break;
        }

        if (m_displayView.TryGetScoreDigitRotation(90f, 0f, m_rotationDuration, out var scoreRoutine))
        {
            yield return scoreRoutine;
        }
    }
}
