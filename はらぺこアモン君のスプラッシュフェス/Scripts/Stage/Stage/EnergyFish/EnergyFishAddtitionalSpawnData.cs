using UnityEngine;

[System.Serializable]
public class EnergyFishAddtitionalSpawnData 
{
    //魚の生成位置はEnergyFishAdditionalSpawnクラスを持つオブジェクトの位置を基準にするため、ここでは位置情報は持たない
    [SerializeField]
    private float spawnTime;//魚を生成する時間
    [SerializeField]
    private AdditionalSpawnedEnergyFishData[] additionalSpawnedEnergyFishDataArray;//生成するエナジーフィッシュのデータ配列

}
