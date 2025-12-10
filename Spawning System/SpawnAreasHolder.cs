using System.Collections.Generic;
using UnityEngine;

public class SpawnAreasHolder : MonoBehaviour
{
    [Header("Assign one PointsTransformHolder per spawn area")]
    public List<PointsTransformHolder> spawnAreas;

    public Transform GetRandomPointInArea(int areaIndex)
    {
        if (spawnAreas == null || areaIndex < 0 || areaIndex >= spawnAreas.Count)
        {
            Debug.LogWarning($"Area index {areaIndex} out of bounds.");
            return null;
        }

        return spawnAreas[areaIndex].GetRandomPoint();
    }
}
