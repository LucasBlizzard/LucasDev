using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : PersistentSingleton<ObjectPoolManager>
{
    [Header("Pool Settings")]
    public Pool pool; // ScriptableObject holding PoolType list

    private Dictionary<PoolableObjects, List<GameObject>> poolDictionary = new();
    private Dictionary<PoolableObjects, PoolType> poolInfoLookup = new(); // now maps to PoolType

    void Start()
    {
        if (pool == null)
        {
            Debug.LogWarning("No Pool ScriptableObject assigned!");
            return;
        }

        // Initialize all pools from the ScriptableObject
        foreach (PoolType poolType in pool.pools)
        {
            if (poolType == null) continue;

            poolInfoLookup[poolType.tag] = poolType;

            List<GameObject> objectList = new List<GameObject>();
            for (int i = 0; i < poolType.size; i++)
            {
                GameObject obj = Instantiate(poolType.prefab);
                obj.SetActive(false);
                obj.transform.parent = transform;
                objectList.Add(obj);
            }

            poolDictionary.Add(poolType.tag, objectList);
        }
    }

    public GameObject SpawnFromPool(PoolableObjects tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool with tag '{tag}' does not exist.");
            return null;
        }

        List<GameObject> objectList = poolDictionary[tag];

        foreach (GameObject obj in objectList)
        {
            if (obj != null && !obj.activeInHierarchy)
            {
                obj.transform.SetPositionAndRotation(position, rotation);
                obj.SetActive(true);
                return obj;
            }
        }

        // If none available, expand the pool
        return AddObjToPool(tag, position, rotation);
    }

    public void ReturnToPool(PoolableObjects tag, GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(transform, false);
    }

    private GameObject AddObjToPool(PoolableObjects tag, Vector3 position, Quaternion rotation)
    {
        if (!poolInfoLookup.ContainsKey(tag))
        {
            Debug.LogWarning($"Cannot expand pool '{tag}' because it wasn't found.");
            return null;
        }

        PoolType poolType = poolInfoLookup[tag];
        GameObject obj = Instantiate(poolType.prefab);
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        obj.transform.parent = transform;

        poolDictionary[tag].Add(obj);
        return obj;
    }
}



[CreateAssetMenu(fileName = "NewPool", menuName = "Object Pool/Pool")]
public class Pool : ScriptableObject
{
    public List<PoolType> pools = new();
}

[System.Serializable]
public class PoolType
{
    public PoolableObjects tag;
    public GameObject prefab;
    public int size = 10;
}
