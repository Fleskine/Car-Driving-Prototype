using UnityEngine;
using UnityEngine.InputSystem;

public class HeadlightController : MonoBehaviour
{
    private enum LightBeamStates
    {
        Off,
        LowBeam,
        HighBeam
    }

    LightBeamStates currentLightBeamState;
    private Light [] headlights;
    private Renderer vehicleRenderer;
    private Material headLightsMaterial;
    private Material brakeLightsMaterial;
    private InputAction moveAction;
    private float forwardInput;

    private InputAction headlightsToggleAction;
    void Awake()
    {
        // Getting SpotLight components for headlights
        headlights = transform.Find("Headlights")
            .GetComponentsInChildren<Light>(true);
        
        // Getting car renderer containing materials
        vehicleRenderer = transform.Find("Base_Car").
            GetComponent<Renderer>();

        // Brake lights material
        brakeLightsMaterial = vehicleRenderer.materials[5];

        // Headlights material
        headLightsMaterial = vehicleRenderer.materials[3];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLightBeamState = LightBeamStates.Off;

        headlightsToggleAction = InputSystem.actions.FindAction("ToggleHeadLights");

        headLightsMaterial.DisableKeyword("_EMISSION");

        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        forwardInput = moveAction.ReadValue<Vector2>().y;
        Debug.Log($"Forward Input: {forwardInput}");
        ToggleHeadlightStates();
        ToggleHeadLights(currentLightBeamState);
    }

    // Track current light setting
    void ToggleHeadlightStates()
    {
        if(headlightsToggleAction.WasPressedThisFrame())
        {
            if(currentLightBeamState == LightBeamStates.Off)
            {
                currentLightBeamState = LightBeamStates.LowBeam;
            }
            else if(currentLightBeamState == LightBeamStates.LowBeam)
            {
                currentLightBeamState = LightBeamStates.HighBeam;
            }
            else
            {
                currentLightBeamState = LightBeamStates.Off;
            }
        }
    }

    // Update headlights' visual state
    void ToggleHeadLights(LightBeamStates lightBeamState)
    {
        if(lightBeamState == LightBeamStates.Off)
        {
            foreach (var headlight in headlights)
            {
                headlight.enabled = false;
            }
            headLightsMaterial.DisableKeyword("_EMISSION");
        }
        else
        {
            float colourIntensity = lightBeamState == LightBeamStates.LowBeam ? 1f : 2.5f;
            float lightIntensity = lightBeamState == LightBeamStates.LowBeam ? 20f : 30f;
            float lightRange = lightBeamState == LightBeamStates.LowBeam ? 10f : 20f;
            
            foreach (var headlight in headlights)
            {
                headlight.enabled = true;
                headlight.intensity = lightIntensity;
                headlight.range = lightRange;
            }
            headLightsMaterial.EnableKeyword("_EMISSION");
            headLightsMaterial.SetColor("_EmissionColor", Color.white * colourIntensity);
            ToggleBrakeLightsOnHeadlightsActive();
        }
    }

    void ToggleBrakeLightsOnHeadlightsActive()
    {
        // Maintain brake lights intensity if braking, otherwise reduce intensity 
        if(forwardInput < 0)
        {
            brakeLightsMaterial.EnableKeyword("_EMISSION");
            brakeLightsMaterial.SetColor("_EmissionColor", Color.red * 4f);
        }
        else
        {
            brakeLightsMaterial.EnableKeyword("_EMISSION");
            brakeLightsMaterial.SetColor("_EmissionColor", Color.red * 0.2f);
        }
    }
}
