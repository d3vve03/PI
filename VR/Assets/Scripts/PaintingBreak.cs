using UnityEngine;

public class PaintingBreak : MonoBehaviour
{
    
    public GameObject wholePainting;
    public GameObject messageText;   
    public GameObject piecesGroup;   

    public void BreakArt()
    {
        if (wholePainting != null) wholePainting.SetActive(false);
        if (messageText != null) messageText.SetActive(false);
        if (piecesGroup != null) piecesGroup.SetActive(true);

        Debug.Log("Art Touched! Hiding message and painting.");
    }
}