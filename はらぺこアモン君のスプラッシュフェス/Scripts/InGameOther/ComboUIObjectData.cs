using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ComboUIData", menuName = "ScriptableObjects/ComboUIObjectData", order = 1)]
public class ComboUIObjectData : ScriptableObject
{
    [SerializeField]
    private Sprite[] comboAnimSprites;
    public Sprite[] ComboAnimSprites => comboAnimSprites;

    [SerializeField]
    private Sprite[] comboIconBlinkAnimSprites;

    public Sprite[] ComboIconBlinkAnimSprites => comboIconBlinkAnimSprites;

    [System.Serializable]
    public class SpriteArray
    {
        public Sprite[] items;
    }

    [SerializeField]
    [Tooltip("0-9の数字スプライトアニメーション")]
    private List<SpriteArray> comboNumSprites;

    [SerializeField]
    [Tooltip("0-9の数字点滅アニメーション")]
    private List<SpriteArray> comboNumBlinkSprite;

    [SerializeField]
    private Sprite[] timessignSprites;
    public Sprite[] TimessignSprites => timessignSprites;
    [SerializeField]
    private Sprite[] timessignBlinkSprites;
    public Sprite[] TimessignBlinkSprites => timessignBlinkSprites;

    [SerializeField]
    private Sprite[] periodSprites;
    public Sprite[] PeriodSprites => periodSprites;

    [SerializeField]
    private Sprite[] periodBlinkSprites;
    public Sprite[] PeriodBlinkSprites => periodBlinkSprites;

    [SerializeField]
    private List<SpriteArray> rateNumSprites;
    public List<SpriteArray> RateNumSprites => rateNumSprites;
    [SerializeField]
    private List<SpriteArray> rateNumBlinkSprites;
    public List<SpriteArray> RateNumBlinkSprites => rateNumBlinkSprites;

    public List<SpriteArray> ComboNumSprites => comboNumSprites;
    public List<SpriteArray> ComboNumBlinkSprite => comboNumBlinkSprite;

    [SerializeField]
    [Tooltip("0-9の数字スプライト（静止画：アニメーション無しの静的表示用）")]
    private Sprite[] digitSprites = new Sprite[10];

    public Sprite[] DigitSprites => digitSprites;
    
    /// <summary>
    /// 互換性：comboNumSpritesを複数桁表示で使用
    /// </summary>
    public List<SpriteArray> DigitAnimSprites => comboNumSprites;
    
    /// <summary>
    /// 互換性：comboNumBlinkSpriteを複数桁表示で使用
    /// </summary>
    public List<SpriteArray> DigitBlinkSprites => comboNumBlinkSprite;

    [Header("点滅オフセット設定")]
    [SerializeField]
    [Tooltip("点滅時にコンボ表示へ適用するオフセット（ワールド座標）")]
    private Vector3 comboBlinkOffset = Vector3.zero;

    public Vector3 ComboBlinkOffset => comboBlinkOffset;
}
