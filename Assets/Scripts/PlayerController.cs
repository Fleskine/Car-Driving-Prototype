using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Movement properties
    public float speed = 5.0f;
    public float turnSpeed = 25.0f;


    // Enables input bindings for the Vehicle in Unity inspector
    public InputAction MoveAction;

    // To store the translation vector based on player's directional input
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialise key listening for user directional input
        MoveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Read key-press vector from user directional input
        moveInput = MoveAction.ReadValue<Vector2>();

        // Forward/Backward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);

        // Left/Right
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * moveInput.x * moveInput.y);

    }

    public void ResetPlayerPosition()
    {
        transform.position = new Vector3(transform.position.x, 0, 0);
        transform.rotation = Quaternion.identity;
    }
}
