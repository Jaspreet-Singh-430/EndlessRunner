using System.Collections.Generic;
using UnityEngine;

public class Reposition : MonoBehaviour
{
    public Transform player;
    //public GameObject groundPrefab;
    public GameObject trackPrefab;
    public GameObject surroundingsPrefab;
    public int railwayTracksOnScreen = 1;
    public float trackLength= 55.1092f;
    public float surroundingLength = 72f;

    private List<GameObject> activeTracks = new List<GameObject>();
    private List<GameObject> activeSurroundings = new List<GameObject>();
    private float spawnZ;
    private float surroundingSpawnZ;
    void Start()
    {
        //trackLength=trackPrefab.transform.localScale.z;
        spawnZ = trackLength;
        surroundingSpawnZ = surroundingLength;
        for (int i = 0; i < railwayTracksOnScreen; i++)
        {
            SpawnRailwayTrack();
        }
        SpawnSurroundings();
    }

    void Update()
    {
        // If player moves forward enough → recycle tile
        if(!PlayerMove.isBumped) {
        if (player.position.z - 20 > (spawnZ - railwayTracksOnScreen * trackLength))
        {
            SpawnRailwayTrack();
            Invoke("DeleteTrack", 10f);
        }
        if (player.position.z - 15 > (surroundingSpawnZ - surroundingLength))
        {
            SpawnSurroundings();
            Invoke("DeleteSurroundings", 5f);
        }
        }
        if (PlayerMove.isBumped) { 
        CancelInvoke("DeleteTrack");
            CancelInvoke("DeleteSurroundings");
        }
    }

    void SpawnRailwayTrack()
    {
        GameObject track = Instantiate(trackPrefab, Vector3.forward * spawnZ, Quaternion.identity);
        activeTracks.Add(track);
        spawnZ += trackLength;
    }
    void SpawnSurroundings()
    {
        GameObject surroundings = Instantiate(surroundingsPrefab, Vector3.forward * surroundingSpawnZ, Quaternion.identity);
        activeSurroundings.Add(surroundings);
        surroundingSpawnZ += surroundingLength;
    }
    void DeleteTrack()
    {
        Destroy(activeTracks[0]);
        activeTracks.RemoveAt(0);
    }
    void DeleteSurroundings()
    {
        Destroy(activeSurroundings[0]);
        activeSurroundings.RemoveAt(0);
    }
}