using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using MuseumGame;

public class MinigameManager : MonoBehaviour
{
    [Header("References")]
    public StatueController statue;

    [Header("Painting Order")]
    [Tooltip("Drag paintings here IN THE CORRECT ORDER they must be interacted with.")]
    public List<PaintingInteractable> correctOrder = new List<PaintingInteractable>();

    [Header("Events")]
    [Tooltip("Fired when the player interacts with a painting in the correct next position.")]
    public UnityEvent<int> onCorrectPainting;

    [Tooltip("Fired when the player makes a wrong-order interaction.")]
    public UnityEvent onWrongOrder;

    [Tooltip("Fired when the entire sequence is complete and the statue accepts it.")]
    public UnityEvent onMinigameComplete;

    [Header("Room Completion")]
    [Tooltip("Optional room component to mark complete. If empty, the manager marks roomIdToComplete directly.")]
    public MuseumRoom roomToComplete;
    public MuseumRoomId roomIdToComplete = MuseumRoomId.Conversations;
    public bool awardPlaqueOnComplete = true;

    [Header("Doors To Next Room")]
    public bool closeDoorsOnStart = true;
    public bool autoResolveDoors = true;
    public GameObject[] doorsToOpen = new GameObject[0];
    public string currentRoomName = "Sala 3 - 1.3";
    public string nextRoomName = "Sala 4";
    public string currentRoomDoorLeafName = "To 1.5_Leaf";
    public string nextRoomDoorLeafName = "To 1.3_Leaf";

    [Header("HUD Feedback")]
    public bool showHudFeedback = true;

    private int _nextExpectedIndex = 0;
    private bool _isActive = false;
    private bool _sequenceComplete = false;
    private bool _completionHandled = false;

    public bool IsActive => _isActive;
    public bool SequenceComplete => _sequenceComplete;

    private void Start()
    {
        ResolveCompletionReferences();

        bool alreadyComplete = (roomToComplete != null && roomToComplete.IsCompleted) ||
                               (MuseumGameManager.Instance != null &&
                                MuseumGameManager.Instance.IsRoomComplete(roomIdToComplete));

        if (alreadyComplete)
        {
            _completionHandled = true;
            SetDoorsState(false);
        }
        else if (closeDoorsOnStart)
        {
            SetDoorsState(true);
        }
    }

    public void BeginMinigame()
    {
        _isActive = true;
        _nextExpectedIndex = 0;
        _sequenceComplete = false;

        foreach (var painting in correctOrder)
            painting.SetInteractable(true);

        SetHudStatus(MuseumHudMessages.MinigameStart);
        Debug.Log("[MinigameManager] Minigame started. " +
                  $"First painting expected: {correctOrder[0].name}");
    }

    public void CompleteMinigame()
    {
        _isActive = false;

        if (_completionHandled)
            return;

        _completionHandled = true;
        ResolveCompletionReferences();

        CompleteRoom();
        SetDoorsState(false);
        if (MuseumGameManager.Instance != null &&
            MuseumGameManager.Instance.CollectedPlaques < MuseumGameManager.Instance.TotalPlaques)
        {
            MuseumGameManager.Instance.SetObjective(MuseumHudMessages.EchoesCompleteObjective);
        }

        onMinigameComplete?.Invoke();
        Debug.Log("[MinigameManager] Minigame fully complete! Passage to next room unlocked.");
    }

    public bool RegisterPaintingInteraction(PaintingInteractable painting)
    {
        if (!_isActive || _sequenceComplete)
        {
            Debug.Log("[MinigameManager] Interaction ignored — minigame not active.");
            return false;
        }

        if (correctOrder[_nextExpectedIndex] == painting)
        {
            onCorrectPainting?.Invoke(_nextExpectedIndex);
            _nextExpectedIndex++;

            SetHudStatus(string.Format(MuseumHudMessages.CorrectPaintingFormat, _nextExpectedIndex, correctOrder.Count));
            Debug.Log($"[MinigameManager] Correct! ({_nextExpectedIndex}/{correctOrder.Count})");

            if (_nextExpectedIndex >= correctOrder.Count)
            {
                _sequenceComplete = true;
                statue.OnPaintingsSolved();
                Debug.Log("[MinigameManager] All paintings done — notifying statue.");
            }

            return true;
        }
        else
        {
            onWrongOrder?.Invoke();
            _nextExpectedIndex = 0;
            SetHudStatus(MuseumHudMessages.WrongOrder);

            Debug.Log($"[MinigameManager] Wrong order! Expected: {correctOrder[_nextExpectedIndex].name}. " +
                       "Resetting sequence.");
            return false;
        }
    }

    private void SetHudStatus(string message)
    {
        if (!showHudFeedback || string.IsNullOrWhiteSpace(message))
            return;

        MuseumHud.EnsureExists()?.SetStatus(message);
    }

    private void CompleteRoom()
    {
        if (roomToComplete != null)
        {
            roomToComplete.MarkComplete();
            return;
        }

        if (MuseumGameManager.Instance == null || roomIdToComplete == MuseumRoomId.None)
            return;

        MuseumGameManager.Instance.MarkRoomComplete(roomIdToComplete);

        if (awardPlaqueOnComplete)
            MuseumGameManager.Instance.TryCollectPlaque(roomIdToComplete);
    }

    private void ResolveCompletionReferences()
    {
        Transform currentRoom = ResolveRoomTransform(currentRoomName);

        if (roomToComplete == null && currentRoom != null)
            roomToComplete = currentRoom.GetComponent<MuseumRoom>();

        if (!autoResolveDoors)
            return;

        List<GameObject> resolvedDoors = doorsToOpen != null
            ? new List<GameObject>(doorsToOpen)
            : new List<GameObject>();
        resolvedDoors.RemoveAll(door => door == null);
        AddDoorIfFound(resolvedDoors, currentRoom, currentRoomDoorLeafName);
        AddDoorIfFound(resolvedDoors, ResolveRoomTransform(nextRoomName), nextRoomDoorLeafName);

        doorsToOpen = resolvedDoors.ToArray();
    }

    private Transform ResolveRoomTransform(string roomName)
    {
        string normalizedRoomName = NormalizeRoomName(roomName);
        if (string.IsNullOrWhiteSpace(normalizedRoomName))
            return null;

        for (Transform current = transform; current != null; current = current.parent)
        {
            if (NormalizeRoomName(current.name) == normalizedRoomName)
                return current;
        }

        Transform[] loadedTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        foreach (Transform candidate in loadedTransforms)
        {
            if (candidate != null && candidate.gameObject.scene.isLoaded &&
                NormalizeRoomName(candidate.name) == normalizedRoomName)
                return candidate;
        }

        return null;
    }

    private static string NormalizeRoomName(string roomName)
    {
        if (string.IsNullOrWhiteSpace(roomName))
            return string.Empty;

        string normalized = roomName.Trim();
        return normalized == "Sala 4 - 1.5" ? "Sala 4" : normalized;
    }

    private void AddDoorIfFound(List<GameObject> doors, Transform roomRoot, string doorName)
    {
        if (roomRoot == null || string.IsNullOrWhiteSpace(doorName))
            return;

        Transform door = FindChildRecursive(roomRoot, doorName);
        if (door != null && !doors.Contains(door.gameObject))
            doors.Add(door.gameObject);
    }

    private Transform FindChildRecursive(Transform parent, string childName)
    {
        if (parent == null)
            return null;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.name == childName)
                return child;

            Transform nested = FindChildRecursive(child, childName);
            if (nested != null)
                return nested;
        }

        return null;
    }

    private void SetDoorsState(bool closed)
    {
        if (doorsToOpen != null)
        {
            foreach (GameObject door in doorsToOpen)
                SetDoorLeafState(door, closed);
        }

        // Resolve and set both sides of the Sala 3–Sala 4 passage directly.
        // The next room can be inactive when the manager first builds its door list.
        SetNamedDoorLeafState(currentRoomName, currentRoomDoorLeafName, closed);
        SetNamedDoorLeafState(nextRoomName, nextRoomDoorLeafName, closed);
    }

    private void SetNamedDoorLeafState(string roomName, string doorLeafName, bool closed)
    {
        Transform roomRoot = ResolveRoomTransform(roomName);
        Transform doorLeaf = FindChildRecursive(roomRoot, doorLeafName);

        if (doorLeaf == null)
        {
            Debug.LogWarning($"[MinigameManager] Could not find '{doorLeafName}' under '{roomName}'.");
            return;
        }

        SetDoorLeafState(doorLeaf.gameObject, closed);
    }

    private static void SetDoorLeafState(GameObject door, bool closed)
    {
        if (door == null)
            return;

        Renderer[] renderers = door.GetComponentsInChildren<Renderer>(true);
        Collider[] colliders = door.GetComponentsInChildren<Collider>(true);

        foreach (Renderer renderer in renderers)
            renderer.enabled = closed;

        foreach (Collider collider in colliders)
            collider.enabled = closed;

        if (renderers.Length == 0 && colliders.Length == 0)
            door.SetActive(closed);
    }
}
