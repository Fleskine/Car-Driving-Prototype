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

    private Rigidbody vehicleRigidbody;
    private InputAction moveAction;
    private float horizontalInput;
    private float verticalInput;

    void Awake()
    {
        vehicleRigidbody = GetComponent<Rigidbody>();

        Transform visualWheelsParent = transform.Find("Car_Wheels");
        int totalVisualWheels = visualWheelsParent.childCount;
        var visualWheels = new Transform[totalVisualWheels];
        for(int i = 0; i < totalVisualWheels; i++)
        {
            visualWheels[i] = visualWheelsParent.GetChild(i);
        }

        frontWheels = GetWheelMeshPair("front", visualWheels);
        rearWheels = GetWheelMeshPair("rear", visualWheels);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

        // UpdateVisualWheelPose("front");
        // UpdateVisualWheelPose("rear");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Transform[] GetWheelMeshPair(string wheelLocation, Transform [] wheels)
    {
        wheelLocation = wheelLocation.ToLower();
        var wheelPair = new Transform[2];
        if(wheelLocation == "front")
        {
            wheelPair = wheels.Where(
                visualWheel => transform.InverseTransformPoint(visualWheel.transform.position).z > vehicleRigidbody.centerOfMass.z)
            .ToArray();
        }
        else if(wheelLocation == "rear")
        {
            wheelPair = wheels.Where(
            visualWheel => transform.InverseTransformPoint(visualWheel.transform.position).z < vehicleRigidbody.centerOfMass.z)
            .ToArray();
        }
        return wheelPair;
    }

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

    void UpdateVisualWheelPose(string wheelLocation)
    {
        wheelLocation = wheelLocation.ToLower();
        if(wheelLocation == "front")
        {
            frontRightWheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            foreach(var wheelMesh in frontWheels)
            {
                wheelMesh.position = pos;
                wheelMesh.rotation = rot;
            }
        }
        else if(wheelLocation == "rear")
        {
            rearRightWheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            foreach(var wheelMesh in rearWheels)
            {
                wheelMesh.position = new Vector3(pos.x, pos.y, pos.z);
                wheelMesh.rotation = rot;
            }            
        }
    }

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
