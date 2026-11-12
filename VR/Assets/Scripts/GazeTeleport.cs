using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using MuseumGame;

public class GazeTeleport : MonoBehaviour
{
    [Header("Settings")]
    public string sceneToLoad;      
    public float gazeTime = 5f;     

    [Header("Distance & Gaze Restrictions")]
    public float maxDistance = 3.0f; 
    [Tooltip("If true, requires the player's head/camera to look directly at the object, ignoring controller rays.")]
    public bool requireHeadGaze = true;

    [Header("Visual Feedback (Optional)")]
    public Image loadingBar;        

    private float timer = 0f;
    private bool isHovered = false;

    
    private string GetCompletedKey()
    {
        return "Completed_" + (sceneToLoad != null ? sceneToLoad.Trim() : "");
    }

    void Update()
    {
        
        if (PlayerPrefs.GetInt(GetCompletedKey(), 0) == 1) 
        {
            ResetTimer();
            return;
        }

        bool isCloseEnough = false;
        bool isHeadLooking = true;

        if (Camera.main != null)
        {
            
            float dist = Vector3.Distance(Camera.main.transform.position, transform.position);
            isCloseEnough = dist <= maxDistance;

            
            if (requireHeadGaze)
            {
                
                Vector3 dirToTarget = (transform.position - Camera.main.transform.position).normalized;
                
                float dotProduct = Vector3.Dot(Camera.main.transform.forward, dirToTarget);
                isHeadLooking = dotProduct > 0.85f;
            }
        }

        
        if (isHovered && isCloseEnough && isHeadLooking)
        {
            timer += Time.deltaTime;

            
            if (loadingBar != null)
            {
                loadingBar.fillAmount = timer / gazeTime;
            }

            
            if (timer >= gazeTime)
            {
                Teleport();
            }
        }
        else
        {
            
            ResetTimer();
        }
    }

    private void ResetTimer()
    {
        timer = 0f;
        if (loadingBar != null) loadingBar.fillAmount = 0;
    }
    
    public void OnGazeEnter()
    {
        if (PlayerPrefs.GetInt(GetCompletedKey(), 0) == 1) return;
        isHovered = true;

        if (sceneToLoad == "ChurchScene")
            MuseumHud.EnsureExists()?.SetStatus(MuseumHudMessages.Room4EntryPrompt, autoHide: false);
    }

    public void OnGazeExit()
    {
        isHovered = false;
        ResetTimer();

        if (sceneToLoad == "ChurchScene")
            MuseumHud.Instance?.ClearStatusIfCurrent(MuseumHudMessages.Room4EntryPrompt);
    }

    private void Teleport()
    {
        Debug.Log("Teleporting to scene: " + sceneToLoad);
        isHovered = false;
        ResetTimer();

        if (sceneToLoad == "ChurchScene")
            MuseumHud.Instance?.ClearStatusIfCurrent(MuseumHudMessages.Room4EntryPrompt);

        SceneManager.LoadScene(sceneToLoad);
    }
}
