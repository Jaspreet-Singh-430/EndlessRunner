using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public Transform player;
    public float spawnTriggerZ = 30f;
    private float lastSpawnZ = 0f;
    
    public float[] trackXPositions = { 0f, 1f, 2f }; // 3 tracks
    
    public float zSpacing = 1f; // distance between coins

    public int minCoins = 3;
    public int maxCoins = 15;
    //HashSet<Vector3> occupiedPositions = new HashSet<Vector3>();
    private void Start()
    {
        InvokeRepeating("SpawnCoinTrail", 1f, 3f);
        //InvokeRepeating("SpawnObstacle", 2f, 2f);
    }
    void Update()
    {

        if (player.position.z > lastSpawnZ + spawnTriggerZ)
        {
            lastSpawnZ = player.position.z;
        }
        
    }
    public void SpawnCoinTrail()
    {
        // 1. Pick random track
        int trackIndex = Random.Range(0, trackXPositions.Length);
        float xPos = trackXPositions[trackIndex];

        // 2. Random number of coins
        int coinCount = Random.Range(minCoins, maxCoins + 1);

        // 3. Spawn coins in a line
        for (int i = 0; i < coinCount; i++)
        {
            Vector3 spawnPos = new Vector3(
                xPos,
                1f, // height (adjust if needed)
                lastSpawnZ+spawnTriggerZ + (i * zSpacing)
            );
            Vector3 gridPos = GetGridPosition(spawnPos);
            //if (ObstacleSpawner.occupiedPositions.Contains(gridPos))
            //{
                Instantiate(coinPrefab, spawnPos, Quaternion.Euler(90f,0f,0f));
                ObstacleSpawner.occupiedPositions.Add(spawnPos);
            //}
        }
    }
    Vector3 GetGridPosition(Vector3 pos)
    {
        return new Vector3(
            Mathf.Round(pos.x),
            Mathf.Round(pos.y),
            Mathf.Round(pos.z)
        );
    }
    
}