using System.Collections.Generic;
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{
    [SerializeField] private GameObject roadPrefab;

    [SerializeField] private Transform roadChunkParent;


    private Vector3 defaultRoadPosition = new Vector3(-56, -2, 25);

    private Vector3 stepRoadPosition = new Vector3(0, 0, 130);

    private List<GameObject> roadChunks = new List<GameObject>();

    private int maxRoadChunks = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < maxRoadChunks; i++)
        {
            if(i == 0)
            {
                Instantiate(roadPrefab, defaultRoadPosition, Quaternion.identity, roadChunkParent);
            }
            else
            {
                Vector3 newRoadChunkPosition = defaultRoadPosition + (stepRoadPosition * i);
                Instantiate(roadPrefab, newRoadChunkPosition, Quaternion.identity, roadChunkParent);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
