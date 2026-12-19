using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[NoAutoStaticsCleanup]
public class RoadGenerator : MonoBehaviour
{
    [SerializeField] private GameObject roadPrefab;

    [SerializeField] private Transform roadChunkParent;
    
    public static RoadGenerator Instance { get; private set; }


    private Vector3 defaultRoadPosition = new Vector3(0, 0, 0);

    private Vector3 stepRoadPosition = new Vector3(0, 0, 130);

    private List<GameObject> roadChunks = new List<GameObject>();

    private int roadChunksToGenerate = 4;

    private int chunksCrossed = 0;

    private int currentChunkIndex = 0;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateRoadChunks();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void GenerateRoadChunks()
    {
        for(int i = 0; i < roadChunksToGenerate; i++)
        {
            GameObject generatedRoadChunk;
            if(i == 0)
            {
                generatedRoadChunk = Instantiate(roadPrefab, defaultRoadPosition, Quaternion.identity, roadChunkParent);
            }
            else
            {
                Vector3 roadChunkPosition = defaultRoadPosition + (stepRoadPosition * i);
                generatedRoadChunk = Instantiate(roadPrefab, roadChunkPosition, Quaternion.identity, roadChunkParent);
            }
            roadChunks.Add(generatedRoadChunk);
        }
    }

    public void GenerateNextRoadChunk()
    {
        chunksCrossed++;
        currentChunkIndex = chunksCrossed - 1;

        Debug.Log("Chunks Crossed: " + chunksCrossed);
        Debug.Log("Current Chunk Index: " + currentChunkIndex);



        if(chunksCrossed >= roadChunksToGenerate) ResetRoadChunk();
        
        if(chunksCrossed > 2)
        {
            int oldestRoadChunkIndex = currentChunkIndex - 2;
            GameObject oldestRoadChunk = roadChunks[oldestRoadChunkIndex];
            float oldestRoadChunkPositionZ = oldestRoadChunk.transform.position.z;
            oldestRoadChunk.SetActive(false); 

            float lastRoadChunkPositionZ = roadChunks[roadChunks.Count - 1].transform.position.z;
            oldestRoadChunkPositionZ = lastRoadChunkPositionZ + stepRoadPosition.z;
            oldestRoadChunk.transform.position = new Vector3(defaultRoadPosition.x, defaultRoadPosition.y, oldestRoadChunkPositionZ);
            oldestRoadChunk.SetActive(true);
        }
    }

    private void ResetRoadChunk()
    {
        chunksCrossed = 0;
        currentChunkIndex = 0;
        roadChunks[0].transform.position = defaultRoadPosition;
        roadChunks[0].SetActive(true);
        FindAnyObjectByType<PlayerController>().ResetPlayerPosition();
    }
}
