using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class VRPuzzlePiece : MonoBehaviour
{
    public PuzzlePiece pieceData;
    private XRGrabInteractable _grabInteractable;
    private Rigidbody _rb;
    private PuzzleDragger _dragger;

    private void Awake()
    {
        _grabInteractable = GetComponent<XRGrabInteractable>();
        _rb = GetComponent<Rigidbody>();
        
        
        _rb.useGravity = false;
        _rb.isKinematic = true; 

        
        _grabInteractable.movementType = XRBaseInteractable.MovementType.Kinematic;

        pieceData = GetComponent<PuzzlePiece>();
        _dragger = GetComponent<PuzzleDragger>();

        _grabInteractable.selectEntered.AddListener(OnGrabbed);
        _grabInteractable.selectExited.AddListener(OnReleased);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (pieceData == null || pieceData.IsLocked)
        {
            
            _grabInteractable.interactionManager.SelectCancel(args.interactorObject, _grabInteractable);
            return;
        }
        
        
        if (_dragger != null)
        {
            _dragger.enabled = false;
        }
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (pieceData == null || pieceData.IsLocked) return;

        
        if (_dragger != null)
        {
            _dragger.StopDragging(); 
        }
    }

    private void OnDestroy()
    {
        if (_grabInteractable != null)
        {
            _grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            _grabInteractable.selectExited.RemoveListener(OnReleased);
        }
    }
}