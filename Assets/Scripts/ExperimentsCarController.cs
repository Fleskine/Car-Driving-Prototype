using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExperimentsCarController : MonoBehaviour
{
    [Header("Motion Properties")]
    [SerializeField] private float maxTorque = 1500f;
    [SerializeField] private float brakeTorque = 1300f;
    [SerializeField] private float brakingFactor = -1f;
    [SerializeField] private float maxTurnAngle = 30f;
    [SerializeField] private float turnAngleDelta = 90f;
    [SerializeField] private float currentSteerAngle = 0f;
    private bool isBraking = false;
    private bool isReversing = false;


    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontLeftWheelCollider;
    [SerializeField] private WheelCollider frontRightWheelCollider;
    [SerializeField] private WheelCollider rearLeftWheelCollider;
    [SerializeField] private WheelCollider rearRightWheelCollider;


    [SerializeField] private Transform [] frontWheels;
    // [SerializeField] private Transform [] rearWheels;

    private Transform frontLeftWheelMesh;
    private Transform frontRightWheelMesh;
    private Transform [] rearWheelsAxleMesh;
    private Transform steeringWheelMesh;

    private bool isBlinkOn = false;
    private Material leftIndicator;
    private Material rightIndicator;
    private Material brakeLights;
    private Material reverseLights;

    private float blinkInterval = 0.5f;

    private Rigidbody vehicleRigidbody;
    private InputAction moveAction;
    private InputAction reverseToggleAction;
    private InputAction indicatorToggleAction;

    private float sideInput;
    private float forwardInput;
    private float indicatorToggleValue;
    private bool isLeftIndicating = false;
    private bool isRightIndicating = false;

    private TextMeshProUGUI speedDisplayText;


    void Awake()
    {
        vehicleRigidbody = GetComponent<Rigidbody>();
        Vector3 vehicleCenterOfMass = vehicleRigidbody.centerOfMass;
        vehicleCenterOfMass.y -= 0.9f;
        vehicleRigidbody.centerOfMass = vehicleCenterOfMass;

        Transform visualWheelsParent = transform.Find("Car_Wheels");
        int totalVisualWheels = visualWheelsParent.childCount;
        var visualWheels = new Transform[totalVisualWheels];
        for(int i = 0; i < totalVisualWheels; i++)
        {
            visualWheels[i] = visualWheelsParent.GetChild(i);
        }
        

        frontWheels = GetWheelMeshPair("front", visualWheels);
        rearWheelsAxleMesh = GetWheelMeshPair("rear", visualWheels);

        SetIndividualWheelMeshes(frontWheels);

        steeringWheelMesh = transform.Find("Car_Steering_Wheel");

        Material [] vehicleMaterials = GetVehicleMaterials();
        InitMaterialRefs(vehicleMaterials);

        speedDisplayText = GetComponentInChildren<TextMeshProUGUI>();  
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        reverseToggleAction = InputSystem.actions.FindAction("ToggleReverse");
        indicatorToggleAction = InputSystem.actions.FindAction("Indicate");

        speedDisplayText.text = "0 km/h";
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        sideInput = moveValue.x;
        forwardInput = moveValue.y;

        indicatorToggleValue = indicatorToggleAction.ReadValue<float>();

        ToggleReverseMode();
        ToggleReverseLights(isReversing);

        ToggleIndicator();
        UpdateIndicatorMesh(leftIndicator, isLeftIndicating);
        UpdateIndicatorMesh(rightIndicator, isRightIndicating);        
    }

    void FixedUpdate()
    {
        SteerFrontWheels(frontLeftWheelCollider, frontRightWheelCollider);

        isBraking = forwardInput <= -0.1f;
        if(isBraking)
        {
            ApplyBraking();
        }
        else
        {
            Accelerate(isReversing);
        }

        UpdateFrontVisualWheelPose(frontLeftWheelCollider, frontLeftWheelMesh);
        UpdateFrontVisualWheelPose(frontRightWheelCollider, frontRightWheelMesh);
        UpdateRearWheelPose(rearLeftWheelCollider, rearWheelsAxleMesh);
        UpdateRearWheelPose(rearRightWheelCollider, rearWheelsAxleMesh);

        displaySpeed();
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
        // maxTurnAngle = (vehicleRigidbody.linearVelocity.magnitude * 3.6f) >= 50f ? 15f : 30f; 
        float speedKmh = vehicleRigidbody.linearVelocity.magnitude * 3.6f;
        float speedFactor = Mathf.InverseLerp(0f, 100f, speedKmh);
        maxTurnAngle = Mathf.Lerp(30f, 8f, speedFactor);
        float smootheningFactor = Mathf.Abs(sideInput) > 0.1f ? Mathf.Sign(sideInput) : 0f;
        currentSteerAngle = Mathf.MoveTowards(
            currentSteerAngle,
            maxTurnAngle * smootheningFactor,
            turnAngleDelta * Time.fixedDeltaTime
        );
        frontLeftCollider.steerAngle = currentSteerAngle;
        frontRightCollider.steerAngle = currentSteerAngle;

        steeringWheelMesh.localRotation = Quaternion.Euler(0f, 0f, -currentSteerAngle * 10f);
    }

    // Matches front wheel meshes to their respective wheel colliders
    void UpdateFrontVisualWheelPose(WheelCollider wheelCollider, Transform wheelMesh)
    {
        wheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
        wheelMesh.position = pos;
        wheelMesh.rotation = rot;
    }

    void UpdateRearWheelPose(WheelCollider wheelCollider, Transform [] rearWheelAxleMesh)
    {
        wheelCollider.GetWorldPose(out _, out Quaternion rot);
        foreach(var wheel in rearWheelAxleMesh)
        {
            wheel.rotation = rot;
        }
    }

    void ApplyBraking()
    {
        ToggleBrakeLights(true);
        rearLeftWheelCollider.motorTorque = 0f;
        rearRightWheelCollider.motorTorque = 0f;
        
        float currentBrakeForce = Mathf.Abs(forwardInput) * brakeTorque;
        rearLeftWheelCollider.brakeTorque = currentBrakeForce;
        rearRightWheelCollider.brakeTorque = currentBrakeForce;
        frontLeftWheelCollider.brakeTorque = currentBrakeForce;
        frontRightWheelCollider.brakeTorque = currentBrakeForce; 
    }

    void Accelerate(bool isReversing)
    {
        ToggleBrakeLights(false);
        rearLeftWheelCollider.brakeTorque = 0f;
        rearRightWheelCollider.brakeTorque = 0f;
        frontLeftWheelCollider.brakeTorque = 0f;
        frontRightWheelCollider.brakeTorque = 0f; 

        if(isReversing)
        {
            rearLeftWheelCollider.motorTorque = forwardInput * maxTorque * brakingFactor;
            rearRightWheelCollider.motorTorque = forwardInput * maxTorque * brakingFactor;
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
        leftIndicator = vehicleMaterials[2];
        rightIndicator = vehicleMaterials[6];
        reverseLights = vehicleMaterials[4];
        brakeLights = vehicleMaterials[5];
    }

    // Toggle brake lights 
    void ToggleBrakeLights(bool turnOn)
    {
        if(turnOn)
        {
            brakeLights.EnableKeyword("_EMISSION");
            brakeLights.SetColor("_EmissionColor", Color.red * 4f);
        }
        else
        {
            brakeLights.SetColor("_EmissionColor", new Color32(113, 0, 0, 0));
            brakeLights.DisableKeyword("_EMISSION");
        }
    }

    // Switching into reverse or drive 
    void ToggleReverseMode()
    {
        if(reverseToggleAction.WasPressedThisFrame())
        {
            float forwardSpeed = transform.InverseTransformDirection(vehicleRigidbody.linearVelocity).z;

            if(Math.Abs(forwardSpeed) < 0.5f)
            {
                isReversing = !isReversing;
            }
        }
    }

    // Toggle reverse lights
    void ToggleReverseLights(bool isReversing)
    {
        if(isReversing)
        {
            reverseLights.EnableKeyword("_EMISSION");
            reverseLights.SetColor("_EmissionColor", Color.white * 0.85f);
        }
        else
        {
            reverseLights.DisableKeyword("_EMISSION");
        }
    }

    // Toggle left or right indicator
    void ToggleIndicator()
    {
        if(indicatorToggleAction.WasPressedThisFrame())
        {
            if(indicatorToggleValue < 0.1) // Left
            {
                isLeftIndicating = !isLeftIndicating;
                if(isRightIndicating) isRightIndicating = false;
            }
            else if(indicatorToggleValue > 0.1) // Right
            {
                isRightIndicating = !isRightIndicating;
                if(isLeftIndicating) isLeftIndicating = false;
            } 

            CancelInvoke(nameof(FlipBlink));
            if (isLeftIndicating || isRightIndicating)
            {
                isBlinkOn = false; 
                InvokeRepeating(nameof(FlipBlink), 0f, blinkInterval);
            }
            else
            {
                isBlinkOn = false;
            }
        }
    }

    // Update blinker state tracker
    void FlipBlink() => isBlinkOn = !isBlinkOn;

    // Visually blink the indicator on or off
    void UpdateIndicatorMesh(Material indicatorMesh, bool isIndicating)
    {
        if(isIndicating && isBlinkOn)
        {    
            indicatorMesh.EnableKeyword("_EMISSION");
            indicatorMesh.SetColor("_EmissionColor", Color.orange * 2f);
        }
        else
        {
            indicatorMesh.DisableKeyword("_EMISSION");
        }
    }

    // Displays speed in km/h
    void displaySpeed()
    {
        int linearSpeed = (int) (vehicleRigidbody.linearVelocity.magnitude * 3.6f);
        speedDisplayText.text = $"{linearSpeed} km/h";
    }

}
