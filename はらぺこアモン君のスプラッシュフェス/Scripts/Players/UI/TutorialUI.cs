using UnityEngine;
using UnityEngine.UI;

public class TutorialUI: MonoBehaviour
{
    [SerializeField] 
    private Image m_smallSplash;//小スプラッシュ
    [SerializeField]
    private Image m_nomalSplash;//中スプラッシュ
    [SerializeField]
    private Image m_bigSplash;  //大スプラッシュ
    [SerializeField]
    private Image m_eatFish;    //□魚を食べる    
    [SerializeField]
    private Image m_crashStone; //□岩を壊す
    [SerializeField]
    private Image m_gameStart;  //□ゲームスタート

    void Start()
    {
        
    }
}