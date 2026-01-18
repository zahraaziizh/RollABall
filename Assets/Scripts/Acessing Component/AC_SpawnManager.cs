using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AC_SpawnManager : MonoBehaviour
{
    public GameObject pickupPrefab; //prefab yang mau di spawn
    public float spawnRangeX = 8f; //area spawn horizontal
    public float spawnRangeZ = 8f; //area spawn depth
    public float spawnY = 0f; //tinggi spawn
    public float spawnInterval = 3f; //jeda spawn
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnPickup", 1f, spawnInterval);
    }

    void SpawnPickup()
    {
        float x = Random.Range(-spawnRangeX, spawnRangeX);
        float z = Random.Range(-spawnRangeZ, spawnRangeZ);
        
        Vector3 spawnPos = new Vector3(x, spawnY, z);
        Instantiate(pickupPrefab, spawnPos, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
