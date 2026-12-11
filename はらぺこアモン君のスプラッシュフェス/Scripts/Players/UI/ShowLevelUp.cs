using UnityEngine;

/// <summary>
/// プレイヤーがレベルアップした時に、プレイヤーの上に画像を表示するクラス
/// 
/// 【引継ぎ用説明】
/// CoinCounterのLevelUpEventを購読し、
/// レベルアップ時にShowPictureOnPlayerを通じて
/// プレイヤーの頭上に画像を表示します。
/// 
/// 【機能説明】
/// - OnEnable/OnDisableで自動的にイベント登録/解除
/// - ShowPictureOnPlayerに表示処理を委譲
/// - スプライト・サイズはインスペクタで設定可能
/// 
/// 【注意点】
/// - m_showPictureOnPlayerがnullの場合、表示処理は実行されない
/// - Initialize()メソッドがShowPictureOnPlayerで呼ばれることを前提
/// </summary>
public class ShowLevelUp : MonoBehaviour
{
    [SerializeField]
    private ShowPictureOnPlayer m_showPictureOnPlayer;
    [SerializeField]
    private Sprite m_levelUpSprite;
    [SerializeField]
    private Vector2 m_imageSize = new Vector2(100, 100);
    [SerializeField]
    private CoinCounter m_coinCounter;
    [SerializeField]
    private int m_requireLevelUp;

    private void OnEnable()
    {
        CoinCounter.LevelUpEvent += ShowLevelUpImage;    
    }
    private void OnDisable()
    {
        CoinCounter.LevelUpEvent -= ShowLevelUpImage;
    }
    public void ShowLevelUpImage(int score)
    {
        if (m_showPictureOnPlayer != null && m_levelUpSprite != null)
        {
            m_showPictureOnPlayer.ShowImage(m_levelUpSprite, m_imageSize);
        }
    }
}
