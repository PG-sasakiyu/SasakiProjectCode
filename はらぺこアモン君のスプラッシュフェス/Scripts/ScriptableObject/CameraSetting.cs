using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "CameraSetting", menuName = "OutgameSetting/CameraSetting", order = 1)]

/// <summary>
/// カメラの設定を管理するScriptableObject
/// 視野角、ステージ範囲、ズーム制限などを設定
/// </summary>
public class CameraSetting : ScriptableObject
{
    [Header("視野角")]
    [SerializeField] private float fieldOfView = 30f;

    [Header("ステージ範囲（カメラ中心の制限）")]
    [SerializeField] private Vector2 stageMin = new Vector2(-10f, -10f); // ステージの最小座標
    [SerializeField] private Vector2 stageMax = new Vector2(10f, 10f); // ステージの最大座標

    [Header("カメラの拡大縮小制限")]
    [SerializeField] private float minZoom = 5f; // 最小ズーム距離（カメラが近づける限界）
    [SerializeField] private float maxZoom = 20f; // 最大ズーム距離（カメラが離れる限界）
    [SerializeField] private float[] zoomByEvolution; // 進化レベルごとのズーム距離配列

    [Header("その他設定")]
    [SerializeField] private float margin = 2f; // プレイヤーが画面端に近づくときの余白


    // 以下、各プロパティのゲッター
    public Vector2 StageMin => stageMin;
    public Vector2 StageMax => stageMax;

    public float MinZoom => minZoom;
    public float MaxZoom => maxZoom;

    public float[] ZoomByEvolution => zoomByEvolution;


    public float Margin => margin;
    public float FieldOfView => fieldOfView;
}
