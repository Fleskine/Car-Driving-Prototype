using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    private float maxTorque = 1500f;
    private float brakeTorque = 1600f;
    private float maxTurnAngle = 30f;

    [SerializeField] private WheelCollider frontLeftWheelCollider;
    [SerializeField] private WheelCollider frontRightWheelCollider;
    [SerializeField] private WheelCollider rearLeftWheelCollider;
    [SerializeField] private WheelCollider rearRightWheelCollider;


    [SerializeField] Transform frontLeftWheel;
    [SerializeField] Transform frontRightWheel;
    [SerializeField] Transform rearLeftWheel;
    [SerializeField] Transform rearRightWheel;

    private bool isBraking;

    private InputAction moveAction;

    private Rigidbody rigidBody;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        Vector3 centerOfMass = rigidBody.centerOfMass;
        centerOfMass.y += -0.5f;
        rigidBody.centerOfMass = centerOfMass;

        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    // void Update()
    // {
        
    // }

    void FixedUpdate()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        frontLeftWheelCollider.steerAngle = moveValue.x * maxTurnAngle;
        frontRightWheelCollider.steerAngle = moveValue.x * maxTurnAngle; 

        isBraking = moveValue.y <= -0.01f;
        if(isBraking)
        {
            rearLeftWheelCollider.motorTorque = 0f;
            rearRightWheelCollider.motorTorque = 0f;
            
            float currentBrake = Mathf.Abs(moveValue.y) * brakeTorque;
           
            rearLeftWheelCollider.brakeTorque = currentBrake;
            rearRightWheelCollider.brakeTorque = currentBrake;
            frontLeftWheelCollider.brakeTorque = currentBrake;
            frontRightWheelCollider.brakeTorque = currentBrake; 
        }
        else
        {
            rearLeftWheelCollider.brakeTorque = 0f;
            rearRightWheelCollider.brakeTorque = 0f;
            frontLeftWheelCollider.brakeTorque = 0f;
            frontRightWheelCollider.brakeTorque = 0f; 

            rearLeftWheelCollider.motorTorque = moveValue.y * maxTorque;
            rearRightWheelCollider.motorTorque = moveValue.y * maxTorque;
        }

        UpdateVisualWheelPose(frontLeftWheelCollider, frontLeftWheel);
        UpdateVisualWheelPose(frontRightWheelCollider, frontRightWheel);
        UpdateVisualWheelPose(rearRightWheelCollider, rearRightWheel);
        UpdateVisualWheelPose(rearLeftWheelCollider, rearLeftWheel);
    }

    void UpdateVisualWheelPose(WheelCollider collider, Transform visualWheel)
    {
        collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
        visualWheel.position = pos;
        visualWheel.rotation = rot;
    }
}
