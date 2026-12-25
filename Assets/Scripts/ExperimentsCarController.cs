using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExperimentsCarController : MonoBehaviour
{
    [Header("Motion Properties")]
    [SerializeField] private float maxTorque = 1500f;
    [SerializeField] private float brakeTorque = 1300f;
    [SerializeField] private float maxTurnAngle = 30f;
    [SerializeField] private float turnAngleDelta = 30f;
    [SerializeField] private float currentSteerAngle = 0f;
    private bool isBraking = false;
    private bool isReversing = false;


    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontLeftWheelCollider;
    [SerializeField] private WheelCollider frontRightWheelCollider;
    [SerializeField] private WheelCollider rearLeftWheelCollider;
    [SerializeField] private WheelCollider rearRightWheelCollider;


    [SerializeField] private Transform [] frontWheels;
    [SerializeField] private Transform [] rearWheels;

    private Transform frontLeftWheelMesh;
    private Transform frontRightWheelMesh;
    private Transform steeringWheelMesh;
    private Material leftIndicator;
    private Material brakeLights;


    private Rigidbody vehicleRigidbody;
    private InputAction moveAction;
    private InputAction toggleReverseAction;
    private float sideInput;
    private float forwardInput;

    void Awake()
    {
        vehicleRigidbody = GetComponent<Rigidbody>();
        Vector3 vehicleCenterOfMass = vehicleRigidbody.centerOfMass;
        vehicleCenterOfMass.y -= 0.6f;
        vehicleRigidbody.centerOfMass = vehicleCenterOfMass;

        Transform visualWheelsParent = transform.Find("Car_Wheels");
        int totalVisualWheels = visualWheelsParent.childCount;
        var visualWheels = new Transform[totalVisualWheels];
        for(int i = 0; i < totalVisualWheels; i++)
        {
            visualWheels[i] = visualWheelsParent.GetChild(i);
        }
        

        frontWheels = GetWheelMeshPair("front", visualWheels);
        rearWheels = GetWheelMeshPair("rear", visualWheels);

        SetIndividualWheelMeshes(frontWheels);

        steeringWheelMesh = transform.Find("Car_Steering_Wheel");

        Material [] vehicleMaterials = GetVehicleMaterials();
        InitMaterialRefs(vehicleMaterials);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        toggleReverseAction = InputSystem.actions.FindAction("ToggleReverse");
    }

        // Update is called once per frame
    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        sideInput = moveValue.x;
        forwardInput = moveValue.y;

        isBraking = forwardInput <= -0.1f;
        ToggleReverseMode();
    }

    void FixedUpdate()
    {
        SteerFrontWheels(frontLeftWheelCollider, frontRightWheelCollider);

        // isBraking = moveValue.y <= -1f;
        if(isBraking)
        {
            ApplyBraking();
        }
        else
        {
            Accelerate();
        }


        UpdateFrontVisualWheelPose(frontLeftWheelCollider, frontLeftWheelMesh);
        UpdateFrontVisualWheelPose(frontRightWheelCollider, frontRightWheelMesh);
    }

    // Pairs wheel meshes into front and rear
    Transform[] GetWheelMeshPair(string wheelLocation, Transform [] wheels)
    {
        wheelLocation = wheelLocation.ToLower();
        var wheelPair = new Transform[wheelLocation == "front" ? 2 : 1];

        if(wheelLocation == "front")
        {
            wheelPair = wheels.Where(
                visualWheel => transform.InverseTransformPoint(visualWheel.position).z > 0f)
            .ToArray();
        }
        else if(wheelLocation == "rear")
        {
            wheelPair = wheels.Where(
                visualWheel => transform.InverseTransformPoint(visualWheel.position).z < 0f)
            .ToArray();
        }
        return wheelPair;
    }

    // Assign individual wheel meshes from front wheel mesh pair
    void SetIndividualWheelMeshes(Transform [] wheelMeshes)
    {
        for(int i = 0; i < wheelMeshes.Length; i++)
        {
            Vector3 localWheelPosition = transform.InverseTransformPoint(wheelMeshes[i].transform.position);
            if(localWheelPosition.x > 0f)
            {
                frontRightWheelMesh = wheelMeshes[i];
            }
            else
            {
                frontLeftWheelMesh = wheelMeshes[i];
            }
        }
    }

    // Turns the front wheels & steering
    void SteerFrontWheels(WheelCollider frontLeftCollider, WheelCollider frontRightCollider)
    {
        float smootheningFactor = Mathf.Abs(sideInput) > 0.1f ? Mathf.Sign(sideInput) : 0f;
        currentSteerAngle = Mathf.MoveTowards(
            currentSteerAngle,
            maxTurnAngle * smootheningFactor,
            turnAngleDelta * Time.fixedDeltaTime
        );
        frontLeftCollider.steerAngle = currentSteerAngle;
        frontRightCollider.steerAngle = currentSteerAngle;

        steeringWheelMesh.localRotation = Quaternion.Euler(0f, 0f, -currentSteerAngle * 10f);;
    }

    // Matches front wheel meshes to their respective wheel colliders
    void UpdateFrontVisualWheelPose(WheelCollider wheelCollider, Transform wheelMesh)
    {
        wheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
        wheelMesh.position = pos;
        wheelMesh.rotation = rot;
    }

    void UpdateRearVisualWheelPose(WheelCollider wheelCollider, Transform wheelMesh)
    {
        wheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
        wheelMesh.position = pos;
        wheelMesh.rotation = rot;
    }

    void ApplyBraking()
    {
        TurnOnBrakeLights();
        rearLeftWheelCollider.motorTorque = 0f;
        rearRightWheelCollider.motorTorque = 0f;
        
        float currentBrakeForce = Mathf.Abs(forwardInput) * brakeTorque;
        rearLeftWheelCollider.brakeTorque = currentBrakeForce;
        rearRightWheelCollider.brakeTorque = currentBrakeForce;
        frontLeftWheelCollider.brakeTorque = currentBrakeForce;
        frontRightWheelCollider.brakeTorque = currentBrakeForce; 
    }

    void Accelerate()
    {
        TurnOffBrakeLights();
        rearLeftWheelCollider.brakeTorque = 0f;
        rearRightWheelCollider.brakeTorque = 0f;
        frontLeftWheelCollider.brakeTorque = 0f;
        frontRightWheelCollider.brakeTorque = 0f; 

        if(isReversing)
        {
            forwardInput *= -1;
            rearLeftWheelCollider.motorTorque = forwardInput * maxTorque;
            rearRightWheelCollider.motorTorque = forwardInput * maxTorque;
        }
        else
        {
            rearLeftWheelCollider.motorTorque = forwardInput * maxTorque;
            rearRightWheelCollider.motorTorque = forwardInput * maxTorque;
        }
    }

    // Returns an array of materials linked to various vehicle parts
    Material[] GetVehicleMaterials()
    {
        return transform.Find("Base_Car")
            .GetComponent<Renderer>()
            .materials;
    }

    // Initialises material references with specified vehicle material parts
    void InitMaterialRefs(Material [] vehicleMaterials)
    {
        brakeLights = vehicleMaterials[5];
    }

    void TurnOnBrakeLights()
    {
        brakeLights.EnableKeyword("_EMISSION");
        brakeLights.SetColor("_EmissionColor", Color.red * 5f);
    }

    void TurnOffBrakeLights()
    {
        brakeLights.SetColor("_EmissionColor", Color.red * 1f);
        brakeLights.DisableKeyword("_EMISSION");
    }

    void ToggleReverseMode()
    {
        if(toggleReverseAction.WasPressedThisFrame())
        {
            float forwardSpeed = transform.InverseTransformDirection(vehicleRigidbody.linearVelocity).z;

            if(Math.Abs(forwardSpeed) < 0.5f)
            {
                isReversing = !isReversing;
            }
        }
    }
}
