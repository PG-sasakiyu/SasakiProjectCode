using UnityEngine;

[System.Serializable]
public class AdditionalSpawnedEnergyFishData 
{
    [SerializeField]
    private float spawnRate;//魚を生成する確率(0~1)
    [SerializeField]
    private GameObject energyFishPrefab;//生成するエナジーフィッシュのプレハブ
}
