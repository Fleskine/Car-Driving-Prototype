using UnityEngine;

public class SpawnNextRoadChunk : MonoBehaviour
{
    void OnTriggerEnter (Collider other)
    {
        if(other.CompareTag("Player"))
        {
            RoadGenerator.Instance.GenerateNextRoadChunk();
        }
    }
}
