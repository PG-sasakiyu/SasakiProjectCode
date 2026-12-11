using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ゲーム開始および終了時のUI表示と進行管理
/// </summary>
public class TimerUIManager : MonoBehaviour
{
    [SerializeField]
    private Image m_readyUI = null;

    [SerializeField]
    private Image m_goUI = null;

    [SerializeField]
    private Image m_finishUI = null;

    [SerializeField]
    private PlayerManager m_playerManager = null;

    private bool m_isStart = false;

    public bool IsStart { get { return m_isStart; } }

    /// <summary>
    /// UIの初期化と開始シーケンスの実行
    /// </summary>
    private void Start()
    {
        m_readyUI.enabled = false;
        m_goUI.enabled = false;
        m_finishUI.enabled = false;

        StartCoroutine(GameStart());
    }

    /// <summary>
    /// ゲーム開始時のUI表示とプレイヤー操作許可のシーケンス
    /// </summary>
    private IEnumerator GameStart()
    {
        var wait = new WaitForSeconds(1.0f);

        yield return wait;
        SetReadyUI(true);

        yield return wait;
        SetGoUI(true);

        yield return wait;

        m_readyUI.enabled = false;
        m_goUI.enabled = false;
        m_playerManager.SetPlayerMove(true);
        m_isStart = true;
    }

    /// <summary>
    /// ReadyUIの表示切り替えとサウンド再生
    /// </summary>
    public void SetReadyUI(bool set)
    {
        UpdateUIAndSound(m_readyUI, SoundManager.Sound.Ready, set);
    }

    /// <summary>
    /// GoUIの表示切り替えとサウンド再生
    /// </summary>
    public void SetGoUI(bool set)
    {
        UpdateUIAndSound(m_goUI, SoundManager.Sound.Go, set);
    }

    /// <summary>
    /// FinishUIの表示切り替えとサウンド再生
    /// </summary>
    public void SetFinishUI(bool set)
    {
        UpdateUIAndSound(m_finishUI, SoundManager.Sound.Finish, set);
    }

    /// <summary>
    /// 対象UIの表示状態更新および有効化時のサウンド再生
    /// </summary>
    private void UpdateUIAndSound(Image uiImage, SoundManager.Sound soundType, bool isActive)
    {
        uiImage.enabled = isActive;
        if (isActive)
        {
            SoundManager.Instance.OnPlayOneShot((int)soundType);
        }
    }
}