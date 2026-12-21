using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    private float maxTorque = 1500f;
    private float brakeTorque = 1300f;
    private float maxTurnAngle = 30f;
    private float turnAngleDelta = 30f;
    private float currentSteerAngle = 0f;

    [SerializeField] private WheelCollider frontLeftWheelCollider;
    [SerializeField] private WheelCollider frontRightWheelCollider;
    [SerializeField] private WheelCollider rearLeftWheelCollider;
    [SerializeField] private WheelCollider rearRightWheelCollider;


    [SerializeField] private Transform frontLeftWheel;
    [SerializeField] private Transform frontRightWheel;
    [SerializeField] private Transform rearLeftWheel;
    [SerializeField] private Transform rearRightWheel;

    private bool isBraking = false;

    private InputAction moveAction;
    private float horizontalInput;
    private float verticalInput;


    private Rigidbody rigidBody;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.centerOfMass = new Vector3(0f, -0.5f, 0f);

        moveAction = InputSystem.actions.FindAction("Move");
    }

    void FixedUpdate()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        horizontalInput = moveValue.x;
        verticalInput = moveValue.y;

        SteerFrontWheels(frontLeftWheelCollider, frontRightWheelCollider);

        isBraking = moveValue.y <= -0.01f;
        if(isBraking)
        {
            ApplyBraking();
        }
        else
        {
            Accelerate();
        }

        UpdateVisualWheelPose(frontLeftWheelCollider, frontLeftWheel);
        UpdateVisualWheelPose(frontRightWheelCollider, frontRightWheel);
        UpdateVisualWheelPose(rearRightWheelCollider, rearRightWheel);
        UpdateVisualWheelPose(rearLeftWheelCollider, rearLeftWheel);

        // Debug.Log($"Motor: {rearLeftWheelCollider.motorTorque} | Brake: {rearLeftWheelCollider.brakeTorque}");

    }

    // Match the visual wheels with the colliders' angles and rotations
    void UpdateVisualWheelPose(WheelCollider collider, Transform visualWheel)
    {
        collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
        visualWheel.position = pos;
        visualWheel.rotation = rot;
    }

    // Steer the front wheels
    void SteerFrontWheels(WheelCollider frontLeftCollider, WheelCollider frontRightCollider)
    {
        currentSteerAngle = Mathf.MoveTowards(
            currentSteerAngle,
            maxTurnAngle * horizontalInput,
            turnAngleDelta * Time.fixedDeltaTime
        );
        frontLeftCollider.steerAngle = currentSteerAngle;
        frontRightCollider.steerAngle = currentSteerAngle;
    }

    // Apply braking to the wheels
    void ApplyBraking()
    {
        rearLeftWheelCollider.motorTorque = 0f;
        rearRightWheelCollider.motorTorque = 0f;
        
        float currentBrakeForce = Mathf.Abs(verticalInput) * brakeTorque;
        
        rearLeftWheelCollider.brakeTorque = currentBrakeForce;
        rearRightWheelCollider.brakeTorque = currentBrakeForce;
        frontLeftWheelCollider.brakeTorque = currentBrakeForce;
        frontRightWheelCollider.brakeTorque = currentBrakeForce; 
    }

    // Apply acceleration to the wheels
    void Accelerate()
    {
        rearLeftWheelCollider.brakeTorque = 0f;
        rearRightWheelCollider.brakeTorque = 0f;
        frontLeftWheelCollider.brakeTorque = 0f;
        frontRightWheelCollider.brakeTorque = 0f; 

        rearLeftWheelCollider.motorTorque = verticalInput * maxTorque;
        rearRightWheelCollider.motorTorque = verticalInput * maxTorque;
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[SOLID HIT] {collision.gameObject.name} | Parent: {collision.transform.parent?.name} | Impact: {collision.relativeVelocity.magnitude:F2} m/s");
        ContactPoint contact = collision.GetContact(0);

        Debug.Log($"[HIT] My '{contact.thisCollider.name}' hit '{contact.otherCollider.name}' | Speed: {collision.relativeVelocity.magnitude:F1} m/s");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[TRIGGER HIT] {other.gameObject.name} | Parent: {other.transform.parent?.name}");
    }
}
