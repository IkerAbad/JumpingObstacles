using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    private Vector3 spawnPos = new Vector3(25,0,0);
    private float startDelay = 2f;
    private PlayerController playerControllerScript;
    //private float repeatRate = 2f;

    // Start is called before the first frame update
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        Invoke("SpawnObstacle", startDelay);
    }

    // Spawn random obstacle at a random rate
    void SpawnObstacle()
    {
        if (playerControllerScript.gameOver == false)
        {
            // Generate random obstacle number
            int obstacleIndex = Random.Range(0, obstaclePrefabs.Length);

            // Instantiate obstacle
            Instantiate(obstaclePrefabs[obstacleIndex], spawnPos, obstaclePrefabs[obstacleIndex].transform.rotation);

            // Random Spawn Interval between 1 and 3 seconds
            int spawnInterval = Random.Range(1, 4);

            // Call the method and adds the spawnInterval, which is now generated at random. 
            Invoke("SpawnObstacle", spawnInterval);
        }

    }
}
