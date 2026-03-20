using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class ObstacleSpawner : MonoBehaviour
{
    
    public Transform player;
    
    private float lastSpawnObstacleZ = 10f;
    public float spawnTriggerObstacleZ = 20f;
    public GameObject[] obstaclePrefabs;
    public float[] trackXPositions = { 0f, 1f, 2f }; // 3 tracks

    
   public static HashSet<Vector3> occupiedPositions = new HashSet<Vector3>();
    private void Start()
    {
        
        InvokeRepeating("SpawnObstacle", 2f, 2f);
    }
    void Update()
    {

        
        if (player.position.z > lastSpawnObstacleZ)
        {
            lastSpawnObstacleZ = player.position.z;
        }
    }
    
    public void SpawnObstacle()
    {
        int trackIndex = Random.Range(0, trackXPositions.Length);
        float xPos = trackXPositions[trackIndex];

        float z = lastSpawnObstacleZ + Random.Range(10f, 25f);

        Vector3 pos = new Vector3(xPos, 0.7f, z);
        //Vector3 gridPos=GetGridPosition(pos);
        // 🚫 Check if position already has coin
        if (IsOccupied(pos))
            return;

        // ✅ Spawn obstacle
        int index = Random.Range(0, obstaclePrefabs.Length);
        Instantiate(obstaclePrefabs[index], pos, obstaclePrefabs[index].transform.rotation);

        occupiedPositions.Add(pos);
    }
    bool IsOccupied(Vector3 pos)
    {
        return occupiedPositions.Contains(pos);
    }
    
}