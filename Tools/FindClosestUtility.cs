using System.Collections.Generic;
using UnityEngine;

public static class FindClosestUtility
{
    /// <summary>
    /// Finds the closest object to a given position using a position selector.
    /// Works with any object type, even if it isn't a MonoBehaviour.
    /// </summary>
    public static T FindClosestLinear<T>(Vector3 fromPosition, IEnumerable<T> objects, System.Func<T, Vector3> getPosition)
    {
        float closestDist = Mathf.Infinity;
        T closest = default;

        foreach (T obj in objects)
        {
            if (obj == null) continue;

            float dist = Vector3.Distance(getPosition(obj), fromPosition);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = obj;
            }
        }

        return closest;
    }
}
