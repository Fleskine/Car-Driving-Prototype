using UnityEngine;

public class SpawnNextRoadChunk : MonoBehaviour
{
    void OnTriggerEnter (Collider other)
    {
        // Debug.Log ("A collider has entered the DoorObject trigger");
        if(other.CompareTag("Player"))
        {
            RoadGenerator.Instance.GenerateNextRoadChunk();
        }
    }
}
