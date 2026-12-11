using UnityEngine;

/// <summary>
/// 【非推奨】LevelUpPopupControllerを使用してください
/// 
/// 【引継ぎ用説明】
/// このクラスは過去の実装で、現在は非推奨です。
/// 新しい実装ではLevelUpPopupControllerを使用します。
/// 
/// 【互換性保持のため】
/// Awakeでプログラマティックにコンポーネントを追加しており、
/// 既存の呼び出し元に対応しています。
/// </summary>
[System.Obsolete("Use LevelUpPopupController instead")]
public class ShowTextOnPlayer : MonoBehaviour
{
    private LevelUpPopupController m_controller;

    private void Awake()
    {
        m_controller = gameObject.AddComponent<LevelUpPopupController>();
    }

    public void Initialize()
    {
    }
}
