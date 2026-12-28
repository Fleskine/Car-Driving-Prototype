using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;

    private Vector3 offset = new Vector3(0, 5, -9);

    public float followSmoothness = 8f;
    public float rotationSmoothness = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate()
    {
        // transform.position = player.transform.position;
        // transform.position = player.transform.position + new Vector3(0, 5, -7);
        transform.position = player.transform.position + offset;

        // Vector3 desiredPosition = player.transform.position + player.transform.rotation * offset;
        // transform.position = Vector3.Lerp(
        //     transform.position,
        //     desiredPosition,
        //     followSmoothness * Time.deltaTime
        // );

        // // 2. Smoothly rotate the camera to look slightly ahead of the car
        // Vector3 lookTarget = player.transform.position + player.transform.forward * 2f + Vector3.up * 1f;
        // Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position);
        // transform.rotation = Quaternion.Slerp(
        //     transform.rotation,
        //     desiredRotation,
        //     rotationSmoothness * Time.deltaTime
        // );
    }
}
