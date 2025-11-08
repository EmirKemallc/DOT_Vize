using System;
using UnityEngine;
using Random = System.Random;

public class Spawner : MonoBehaviour
{ 
    [SerializeField] private GameObject[] prefabs;
    private float spawntimer = 1.8f;
    private float time;

    private void Update()
    {
        time += Time.deltaTime;
        if (time > spawntimer)
        {
            Spawn();
            time = 0;
        }
    }

    private void Spawn()
    {
        int randomPrefabs = UnityEngine.Random.Range(0, prefabs.Length);
        Vector3 spawnPosition = new Vector3(UnityEngine.Random.Range(-12, 12), 18f, -7);
        Instantiate(prefabs[randomPrefabs], spawnPosition, Quaternion.identity);
        
    }
}
