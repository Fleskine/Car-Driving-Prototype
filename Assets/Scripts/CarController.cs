using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    private float maxTorque = 1200f;
    private float brakeTorque = 1600f;
    private float maxTurnAngle = 30f;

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
        Vector3 centerOfMass = rigidBody.centerOfMass;
        centerOfMass.y += -0.5f;
        rigidBody.centerOfMass = centerOfMass;

        moveAction = InputSystem.actions.FindAction("Move");
        rearLeftWheelCollider.ConfigureVehicleSubsteps(5f, 12, 15);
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
        frontLeftCollider.steerAngle = horizontalInput * maxTurnAngle;
        frontRightCollider.steerAngle = horizontalInput * maxTurnAngle;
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
}
