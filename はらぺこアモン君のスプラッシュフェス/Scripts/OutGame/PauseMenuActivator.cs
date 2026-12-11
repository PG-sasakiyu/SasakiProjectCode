using UnityEngine;

/// <summary>
/// ポーズメニューの表示/非表示を制御するクラス
/// ポーズイベントに応じてメニューとUIの状態を切り替える
/// </summary>
public class PauseMenuActivator : MonoBehaviour
{
    [SerializeField]
    private MenuManager m_menuManager; // メニューマネージャーへの参照

    [SerializeField]
    private GameObject m_pauseMenuUI; // ポーズメニューのUIオブジェクト

    [SerializeField]
    private BackCommand m_backCommand; // 戻るコマンド

    /// <summary>
    /// イベント購読を開始
    /// </summary>
    private void OnEnable()
    {
        CallPause.Pause += OnPauseChanged;
        m_backCommand.BackToGame -= OnPauseChanged;
    }

    /// <summary>
    /// イベント購読を解除
    /// </summary>
    private void OnDisable()
    {
        CallPause.Pause -= OnPauseChanged;
        m_backCommand.BackToGame -= OnPauseChanged;
    }

    /// <summary>
    /// ポーズ状態変更時の処理
    /// メニューとUIの表示状態を切り替える
    /// </summary>
    /// <param name="isPaused">ポーズ中かどうか</param>
    private void OnPauseChanged(bool isPaused)
    {
        m_menuManager.SetMenuActive(isPaused);
        m_pauseMenuUI.SetActive(isPaused);
    }
}
