using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "TD/Wave")]
public class WaveData : ScriptableObject
{
    public List<SpawnAreaWave> areas;
    public int endOfWaveMoney = 0;
}