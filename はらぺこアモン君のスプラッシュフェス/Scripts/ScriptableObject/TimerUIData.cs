using UnityEngine;

[CreateAssetMenu(fileName = "TimerUIData", menuName = "ScriptableObjects/TimerUIData", order = 6)]

public class TimerUIData : ScriptableObject
{
    [SerializeField]
    private Timers m_timers = new Timers();

    [SerializeField]
    private Sprites m_sprites = new Sprites();

    public Timers TimersInfo { get { return m_timers; } private set { m_timers = value; } }
    public Sprites SpritesInfo { get { return m_sprites; } private set { m_sprites = value; } }

    [System.Serializable]
    public class Timers 
    {
        [SerializeField]
        private float[] m_threePosX = new float[(int)Digit.Three];

        [SerializeField]
        private float[] m_towPosX = new float[(int)Digit.Two];

        [SerializeField]
        private float[] m_onePosX = new float[(int)Digit.One];

        public enum Digit
        {
            None,
            One,
            Two,
            Three
        }
        public float[] ThreePosX { get { return m_threePosX; } }
        public float[] TowPosX { get { return m_towPosX; } }
        public float[] OnePosX { get { return m_onePosX; } }
    }

    [System.Serializable]
    public class Sprites
    {
        [SerializeField]
        private Sprite[] m_timerSprite = new Sprite[m_spriteCount];

        private const int m_spriteCount = 10;

        public Sprite[] TimerSprite { get { return m_timerSprite; } }
    }
}

