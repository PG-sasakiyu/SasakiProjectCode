using UnityEngine;

/// <summary>
/// リザルト画面におけるプレイヤーアニメーションの制御
/// </summary>
public class ResultPlayerAnimation : MonoBehaviour
{
    [SerializeField]
    private Animator m_animator = null;

    /// <summary>
    /// アニメーション開始トリガーの設定
    /// </summary>
    public void PlayAnimation()
    {
        m_animator.SetTrigger("Start");
    }
}