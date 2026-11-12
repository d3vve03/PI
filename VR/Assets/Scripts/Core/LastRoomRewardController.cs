using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using MuseumGame.Narrative;

namespace MuseumGame
{
    public class LastRoomRewardController : MonoBehaviour
    {
        [Header("Room trigger")]
        public Vector3 entryTriggerSize = new Vector3(3.4f, 2.4f, 5f);
        public Vector3 entryTriggerCenter = new Vector3(0f, 1.2f, 0f);

        private BoxCollider entryTrigger;
        private Transform desterrado;
        private SimpleDialogueTrigger rewardDialogue;
        private bool playerInsideLastRoom;
        private GameObject lastRoomDoorToLobby;
        private GameObject lobbyDoorToLastRoom;

        private void Awake()
        {
            entryTrigger = GetComponent<BoxCollider>();
            if (entryTrigger == null)
                entryTrigger = gameObject.AddComponent<BoxCollider>();

            entryTrigger.isTrigger = true;
            entryTrigger.size = entryTriggerSize;
            entryTrigger.center = entryTriggerCenter;
        }

        private void Start()
        {
            ResolveReferences();
            bool rewardAlreadyCollected = MuseumGameManager.Instance != null &&
                                          MuseumGameManager.Instance.HasCollectedPlaque(MuseumRoomId.Minigames);
            SetFinalDoorsOpen(rewardAlreadyCollected);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerInsideLastRoom = true;
            if (rewardDialogue != null)
                rewardDialogue.interactionAllowed = true;

            MuseumGameManager manager = MuseumGameManager.Instance;
            if (manager == null)
                return;

            if (manager.HasCollectedPlaque(MuseumRoomId.Minigames))
            {
                manager.SetObjective(MuseumHudMessages.FinalObjective);
                SetFinalDoorsOpen(true);
                return;
            }

            manager.SetObjective(MuseumHudMessages.LastRoomObjective);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerInsideLastRoom = false;
            if (rewardDialogue != null)
                rewardDialogue.interactionAllowed = false;
        }

        private void OnDestroy()
        {
            if (rewardDialogue != null)
                rewardDialogue.onDialogueFinished.RemoveListener(OnRewardDialogueFinished);
        }

        private void ResolveReferences()
        {
            desterrado = FindDescendant(transform, "desterrado");
            Transform lastRoomDoorTransform = FindDescendant(transform, "To 1.1_Leaf");
            lastRoomDoorToLobby = lastRoomDoorTransform != null ? lastRoomDoorTransform.gameObject : null;

            GameObject lobby = GameObject.Find("Lobby 1.1");
            Transform lobbyDoorTransform = lobby != null
                ? FindDescendant(lobby.transform, "To 1.13_Leaf")
                : null;
            lobbyDoorToLastRoom = lobbyDoorTransform != null ? lobbyDoorTransform.gameObject : null;

            if (desterrado == null)
            {
                Debug.LogError("[LastRoomReward] Could not find the Desterrado statue in the last room.", this);
                return;
            }

            Collider statueCollider = desterrado.GetComponent<Collider>();
            if (statueCollider == null)
                statueCollider = CreateStatueCollider(desterrado);

            rewardDialogue = desterrado.GetComponent<SimpleDialogueTrigger>();
            if (rewardDialogue == null)
                rewardDialogue = desterrado.gameObject.AddComponent<SimpleDialogueTrigger>();

            rewardDialogue.speakerName = MuseumHudMessages.Desterrado;
            rewardDialogue.dialogueLines = MuseumHudMessages.DesterradoRewardDialogue;
            rewardDialogue.interactionAllowed = playerInsideLastRoom;
            rewardDialogue.requirePlayerTrigger = false;
            rewardDialogue.xrActivationDistance = 2.5f;
            rewardDialogue.keyboardActivationDistance = 2.5f;
            rewardDialogue.oneShot = true;
            rewardDialogue.onDialogueFinished.RemoveListener(OnRewardDialogueFinished);
            rewardDialogue.onDialogueFinished.AddListener(OnRewardDialogueFinished);

            XRSimpleInteractable interactable = desterrado.GetComponent<XRSimpleInteractable>();
            if (interactable == null)
                interactable = desterrado.gameObject.AddComponent<XRSimpleInteractable>();

            if (interactable.colliders.Count == 0 && statueCollider != null)
                interactable.colliders.Add(statueCollider);

            if (lastRoomDoorToLobby == null)
                Debug.LogError("[LastRoomReward] Could not find To 1.1_Leaf in the last room.", this);
            if (lobbyDoorToLastRoom == null)
                Debug.LogError("[LastRoomReward] Could not find To 1.13_Leaf in the lobby.", this);
        }

        private void OnRewardDialogueFinished()
        {
            MuseumGameManager manager = MuseumGameManager.Instance;
            if (manager == null || manager.HasCollectedPlaque(MuseumRoomId.Minigames))
                return;

            manager.MarkRoomComplete(MuseumRoomId.Minigames);
            bool collected = manager.TryCollectPlaque(MuseumRoomId.Minigames);
            if (!collected && !manager.HasCollectedPlaque(MuseumRoomId.Minigames))
                return;

            SetFinalDoorsOpen(true);
        }

        private void SetFinalDoorsOpen(bool isOpen)
        {
            SetDoorOpen(lastRoomDoorToLobby, isOpen);
            SetDoorOpen(lobbyDoorToLastRoom, isOpen);
        }

        private static void SetDoorOpen(GameObject door, bool isOpen)
        {
            if (door == null)
                return;

            if (isOpen)
            {
                door.SetActive(false);
                return;
            }

            door.SetActive(true);
            foreach (Renderer renderer in door.GetComponentsInChildren<Renderer>(true))
                renderer.enabled = true;
            foreach (Collider collider in door.GetComponentsInChildren<Collider>(true))
                collider.enabled = true;
        }

        private static Transform FindDescendant(Transform parent, string targetName)
        {
            if (parent == null)
                return null;

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child.name == targetName)
                    return child;

                Transform nested = FindDescendant(child, targetName);
                if (nested != null)
                    return nested;
            }

            return null;
        }

        private static Collider CreateStatueCollider(Transform statue)
        {
            Renderer[] renderers = statue.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                return statue.gameObject.AddComponent<BoxCollider>();

            Bounds worldBounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                worldBounds.Encapsulate(renderers[i].bounds);

            Vector3 min = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
            Vector3 max = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
            Vector3 center = worldBounds.center;
            Vector3 extents = worldBounds.extents;

            for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 corner = center + Vector3.Scale(extents, new Vector3(x, y, z));
                Vector3 localCorner = statue.InverseTransformPoint(corner);
                min = Vector3.Min(min, localCorner);
                max = Vector3.Max(max, localCorner);
            }

            BoxCollider box = statue.gameObject.AddComponent<BoxCollider>();
            box.center = (min + max) * 0.5f;
            box.size = max - min;
            return box;
        }
    }
}
