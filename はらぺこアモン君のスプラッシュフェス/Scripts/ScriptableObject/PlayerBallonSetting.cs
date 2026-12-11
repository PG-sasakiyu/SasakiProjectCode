using UnityEngine;

/// <summary>
/// PlayerBalloonに設定するScriptableObject
/// </summary>

[CreateAssetMenu(fileName = "PlayerBallonSetting", menuName = "ScriptableObjects/PlayerBallonSetting", order = 5)]
public class PlayerBallonSetting : ScriptableObject
{
    [Tooltip("シェイクが0の時の大きさ")]
    [SerializeField]
    private float initialBalloonSize = 1.0f;

    [Tooltip("ゲージの増加に対する体積の増加量")]
    [SerializeField]
    private float ballonRate = 0.1f;

    [Tooltip("ふくらんだりしぼんだりする速度")]
    [SerializeField]
    private float ballonSpeed = 5.0f;

    public float InitialBalloonSize => initialBalloonSize;
    public float BallonRate => ballonRate;

    public float BallonSpeed => ballonSpeed;

}
