using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointsTransformHolder : MonoBehaviour
{
    [field: SerializeField] public List<Transform> PointsTransforms { get; private set; } = new();


    private void Awake()
    {
        PointsTransforms.Clear();
        // Get all children Transforms and add to list
        foreach (Transform child in transform)
        {
            PointsTransforms.Add(child);
        }
    }

    public Transform GetRandomPoint()
    {
        if (PointsTransforms == null || PointsTransforms.Count == 0)
        {
            Debug.LogWarning("No points available in PointsTransforms list.");
            return null;
        }

        int randomIndex = Random.Range(0, PointsTransforms.Count);
        return PointsTransforms[randomIndex];
    }
}
