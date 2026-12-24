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
    private float horizontalInput;
    private float verticalInput;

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
    }

        // Update is called once per frame
    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        horizontalInput = moveValue.x;
        verticalInput = moveValue.y;

        isBraking = moveValue.y <= -0.1f;
    }

    void FixedUpdate()
    {
        // Vector2 moveValue = moveAction.ReadValue<Vector2>();
        // horizontalInput = moveValue.x;
        // verticalInput = moveValue.y;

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

        // Debug.Log($"Front Left Wheel Collider: {frontLeftWheelCollider}");
        UpdateFrontVisualWheelPose(frontLeftWheelCollider, frontLeftWheelMesh);
        UpdateFrontVisualWheelPose(frontRightWheelCollider, frontRightWheelMesh);
        // UpdateVisualWheelPose(rearLeftWheelCollider, rearLeftWheelMesh);
        // UpdateVisualWheelPose(rearRightWheelCollider, rearRightWheelMesh);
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
        float smootheningFactor = Mathf.Abs(horizontalInput) > 0.1f ? Mathf.Sign(horizontalInput) : 0f;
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
        
        float currentBrakeForce = Mathf.Abs(verticalInput) * brakeTorque;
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

        rearLeftWheelCollider.motorTorque = verticalInput * maxTorque;
        rearRightWheelCollider.motorTorque = verticalInput * maxTorque;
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
}
