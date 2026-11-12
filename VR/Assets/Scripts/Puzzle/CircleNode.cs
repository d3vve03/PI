using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class CircleNode : MonoBehaviour
{
    [Header("Connections")]
    public CirclePuzzleManager puzzleManager;

    [Header("Gaze Settings")]
    [Tooltip("How close to the center of the screen (in degrees) the player needs to look to target this sphere.")]
    public float gazeToleranceDegrees = 8f;

    private bool isActivated = false;

    void Start()
    {
        
        
    }

    private bool wasTriggerPressedLastFrame = false;

    void Update()
    {
        
        bool isLooking = false;

        if (Camera.main != null)
        {
            Vector3 directionToSphere = (transform.position - Camera.main.transform.position).normalized;
            float lookAngle = Vector3.Angle(Camera.main.transform.forward, directionToSphere);

            if (lookAngle <= gazeToleranceDegrees)
            {
                isLooking = true;
            }
        }

        
        bool isTriggerPressed = false;
        var devices = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();
        UnityEngine.XR.InputDevices.GetDevicesWithCharacteristics(UnityEngine.XR.InputDeviceCharacteristics.Controller, devices);
        
        foreach (var device in devices)
        {
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out bool triggerValue))
            {
                if (triggerValue) isTriggerPressed = true;
            }
        }

        bool triggerPressedThisFrame = isTriggerPressed && !wasTriggerPressedLastFrame;
        wasTriggerPressedLastFrame = isTriggerPressed;

        
        bool keyboardFallback = Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame;

        if (isLooking && !isActivated && (triggerPressedThisFrame || keyboardFallback))
        {
            ActivateCircle();
        }
    }

    
    public void OnVRSelect()
    {
        if (!isActivated)
        {
            ActivateCircle();
        }
    }

    private void ActivateCircle()
    {
        isActivated = true;

        
        GetComponent<Renderer>().material.color = Color.green;

        
        if (puzzleManager != null)
        {
            puzzleManager.OnCircleActivated();
        }
        else
        {
            Debug.LogWarning("CircleNode is missing the PuzzleManager reference!");
        }
    }
}