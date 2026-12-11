using UnityEngine;

[CreateAssetMenu(fileName = "ControllerData", menuName = "ScriptableObjects/ControllerData", order = 1)]
public class ControllerData : ScriptableObject
{
    [SerializeField]
    private float m_ShakeValueMin = 1.5f;

    [SerializeField]
    private float m_stickDeadLine = 0.1f;

    [SerializeField]
    private float m_keyShakeValue = 0.2f;

    [SerializeField]
    private int m_fixValueShake = 2500;

    [SerializeField]
    private int m_requestKeyShakeCount = 6;

    public float ShakeValueMin { get { return m_ShakeValueMin; } private set { m_ShakeValueMin = value; } }
    public float StickDeadLine { get { return m_stickDeadLine; } private set { m_stickDeadLine = value; } }
    public float KeyShakeValue { get { return m_keyShakeValue; } private set { m_keyShakeValue = value; } }
    public int FixValueShake { get { return m_fixValueShake; } private set { m_fixValueShake = value; } }
    public int RequestKeyShakeCount { get { return m_requestKeyShakeCount; } private set { m_requestKeyShakeCount = value; } }
    public float RequestKeyShakeValue { get { return m_keyShakeValue; } private set { m_keyShakeValue = value; } }
}
