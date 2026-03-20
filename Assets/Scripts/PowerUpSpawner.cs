using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class PowerUpSpawner : MonoBehaviour
{
    public GameObject magnetPrefab;
    public Transform player;
    public float spawnDistance = 500f;
    public TextMeshProUGUI distance;
    private float startingPos;
    private float nextSpawnZ = 300f;
    private void Start()
    {
        //startingPos = player.position.z;
    }
    void Update()
    {
        //int val = int.Parse(distance.text.ToString());
        if ((player.position.z) >= nextSpawnZ)
        {
            SpawnMagnet();
            nextSpawnZ=nextSpawnZ+spawnDistance;
        }
        Debug.Log(nextSpawnZ);
    }

    void SpawnMagnet()
    {
        Vector3 spawnPos = new Vector3(RandomLaneX(), 1f, player.position.z + 50f);
        Instantiate(magnetPrefab, spawnPos, Quaternion.identity);
    }

    float RandomLaneX()
    {
        int lane = Random.Range(0, 3); // 3 lanes
        return lane;
    }
}