using UnityEngine;

[CreateAssetMenu(fileName = "ScoreUIData", menuName = "ScriptableObjects/ScoreUIData", order = 7)]

public class ScoreUIData : ScriptableObject
{
    [SerializeField]
    private Sprites m_sprites = new Sprites();

    public Sprites SpritesInfo { get { return m_sprites; } private set { m_sprites = value; } }

    [System.Serializable]
    public class Sprites
    {
        [SerializeField]
        private Sprite m_comma = null;

        [SerializeField]
        private Sprite[] m_scoreSprite = new Sprite[m_spriteCount];

        private const int m_spriteCount = 10;

        public Sprite Comma { get { return m_comma; } }
        public Sprite[] ScoreSprite { get { return m_scoreSprite; } }
    }
}
