using UnityEngine;
using UnityEngine.XR;
using UnityEngine.InputSystem;

namespace MuseumGame.Puzzle
{
    public class GazeSphere : MonoBehaviour
    {
        [Header("Settings")]
        public Material greenMaterial;
        
        [Header("References")]
        public SpherePuzzleManager puzzleManager;
        private Renderer meshRenderer;
        
        private bool isGazedAt = false;
        private bool isAlreadyGreen = false;
        private bool wasTriggerPressedLastFrame = false;

        void Start()
        {
            meshRenderer = GetComponent<Renderer>();
            
            if (puzzleManager == null)
            {
                puzzleManager = FindObjectOfType<SpherePuzzleManager>();
            }
        }

        void Update()
        {
            
            bool isTriggerPressed = false;
            var devices = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, devices);
            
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

            
            if (isGazedAt && !isAlreadyGreen && (triggerPressedThisFrame || keyboardFallback))
            {
                TurnGreen();
            }
        }

        public void OnGazeEnter()
        {
            isGazedAt = true;
        }

        public void OnGazeExit()
        {
            isGazedAt = false;
        }

        private void TurnGreen()
        {
            isAlreadyGreen = true;
            
            
            if (greenMaterial != null && meshRenderer != null)
            {
                meshRenderer.material = greenMaterial;
            }
            
            
            if (puzzleManager != null)
            {
                puzzleManager.ReportSphereGreen();
            }
            else
            {
                Debug.LogWarning("[GazeSphere] SpherePuzzleManager is not assigned!");
            }
        }
    }
}