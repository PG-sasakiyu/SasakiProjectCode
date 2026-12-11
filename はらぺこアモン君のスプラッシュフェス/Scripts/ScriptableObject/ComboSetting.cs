using UnityEngine;

[CreateAssetMenu(fileName = "ComboSetting", menuName = "ScriptableObject/ComboSetting", order = 6)]
public class ComboSetting : ScriptableObject
{
    [SerializeField]
    private int requireTotalScoreToEvolve ;
    [SerializeField]
    private int[] scoreRateByCombo;
    [SerializeField]
    private float comboTimeLimit = 2.0f;
    [SerializeField]
    private float remainTimeToBlinkStart = 1.0f;

    public int RequireTotalScoreToEvolve => requireTotalScoreToEvolve;
    public int[] ScoreRateByCombo => scoreRateByCombo;

    public float ComboTimeLimit => comboTimeLimit;

    public float RemainTimeToBlinkStart => remainTimeToBlinkStart;

}
