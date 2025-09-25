using System.Collections.Generic;
using UnityEngine;

public class CircleSpawner : MonoBehaviour
{
    public GameObject prefab;
    public int targetCount = 20;      // Số lượng object muốn spawn
    public float baseRadius = 2f;     // Bán kính vòng đầu tiên
    public float radiusStep = 2f;     // Mỗi vòng tăng thêm bao nhiêu bán kính
    private List<GameObject> spawnedObjects = new List<GameObject>();
    
    [EasyButtons.Button]
    private void SpawnObjects()
    {
        ClearObjects();
        
        int spawned = 0;
        int ringIndex = 0;

        while (spawned < targetCount)
        {
            int countInRing = 4 + ringIndex; // Vòng đầu có 4, vòng sau có 5,6,...
            float radius = baseRadius + ringIndex * radiusStep;

            for (int i = 0; i < countInRing && spawned < targetCount; i++)
            {
                float angle = i * Mathf.PI * 2f / countInRing; // Góc chia đều
                Vector3 pos = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
                GameObject obj = Instantiate(prefab, pos, Quaternion.identity, transform);
                spawnedObjects.Add(obj);
                spawned++;
            }

            ringIndex++;
        }
    }
    
    [EasyButtons.Button]
    private void ClearObjects()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null)
            {
                DestroyImmediate(obj);
            }
        }
        spawnedObjects.Clear();
    }
    
    [EasyButtons.Button]
    private void GetObjectsInChildren()
    {
        ClearObjects();
        
        foreach (Transform child in transform)
        {
            spawnedObjects.Add(child.gameObject);
        }
    }
}
