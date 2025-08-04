using UnityEngine;
using System.Collections.Generic;
public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject[] terrainPrefabs; // Assign in inspector
    public int poolSize = 5;
    public float segmentLength = 40f;
    public Transform player; 
    private Queue<GameObject> terrainPool = new Queue<GameObject>(); 
    // first in, first out list (FIFO)
    private float nextSpawnZ = 40f;

    void Start()
    {
                         // Spawn initial segments
        // this is a for loop, it runs a fixed number of times
        // this one runs poolSize number of times.
        for (int i = 0; i < poolSize; i++)
        {
            // 
            GameObject obj = Instantiate(terrainPrefabs[Random.Range(0, terrainPrefabs.Length)], 
                                         Vector3.forward * nextSpawnZ, Quaternion.identity);
            terrainPool.Enqueue(obj);
            nextSpawnZ += segmentLength;
        }  
    }

    // Update is called once per frame
    void Update()
    {
            // If the player has passed the first segment, recycle it
        GameObject firstSegment = terrainPool.Peek();
        if (player.position.z - firstSegment.transform.position.z > segmentLength)
        {
            // Move segment to the end
            firstSegment = terrainPool.Dequeue();
            firstSegment.transform.position = Vector3.forward * nextSpawnZ;
            terrainPool.Enqueue(firstSegment);
            nextSpawnZ += segmentLength;
        }   
    }
}
