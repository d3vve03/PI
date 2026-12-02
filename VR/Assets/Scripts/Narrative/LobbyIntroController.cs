using UnityEngine;
using UnityEngine.Events;
using MuseumGame;
using MuseumGame.UI;
using Puzzle;

namespace MuseumGame.Narrative
{
    public class LobbyIntroController : MonoBehaviour
    {
        [Header("References")]
        public MuseumRoom lobbyRoom;
        public SimpleDialogueTrigger introDialogue;
        public ScenePortal firstPortal;

        [Header("Objectives")]
        [Header("Room 2 Setup")]
        public string room2RootName = "Sala 2 - 1.2";
        public string room2MarkerName = "Sala 2 - 1.2 Marker";
        public string puzzleBoardName = "PuzzleBoard_Sala2";
        public string legacyPuzzleCanvasName = "PuzzleCanvas";
        public string room2PuzzleWallName = "WestWall";
        public bool autoPlaceRoom2DisplayOnPlay;
        public Vector3 room2PuzzleLocalPosition = new Vector3(0f, -0.525f, -0.02f);
        public Vector3 puzzleBoardEulerAngles = new Vector3(0f, 90f, 0f);
        public Vector3 puzzleBoardScale = Vector3.one;
        public float puzzleBoardWidth = 0.95f;
        public float puzzleScatterRadius = 0.32f;
        public float puzzleScatterDistanceFromWall = 0.75f;

        [Header("Navigation")]
        public bool openPassageToRoom2 = true;
        public string lobbyBlockoutName = "Lobby 1.1";
        public string lobbySpawnMarkerName = "Lobby 1.1 Marker";
        public string lobbyDoorLeafName = "To 1.2_Leaf";
        public string room2DoorLeafName = "To 1.1_Leaf";

        [Header("Player Spawn")]
        public string playerName = "Player";
        public float playerSpawnHeight = 1f;

        [Header("Flow")]
        public bool resetProgressOnStart = true;
        public bool startDialogueAutomatically;

        [Header("Credits")]
        public CreditsScreen creditsScreen;
        public string[] creditsTeamMembers =
        {
            "Ana Sousa",
            "Arthur Teixeira",
            "Gustavo Teixeira",
            "João Silva"
        };
        public string[] creditsSupervisors =
        {
            "António Fernando Vasconcelos Cunha Castro Coelho",
            "Maria van Zeller de Macedo de Oliveira e Sousa",
            "Mariana Oliveira Magalhães"
        };
        public Sprite[] creditsLogos;

        [Header("Events")]
        public UnityEvent onIntroStarted;
        public UnityEvent onIntroFinished;

        private bool introCompleted;
        private bool finalDialogueEnabled;
        private MuseumRoom room2Room;
        private PuzzleManager puzzleManager;

        void Awake()
        {
            ResolveReferences();
            ConfigureRoom2();

            if (Application.isPlaying)
            {
                PositionPlayerAtLobby();

                if (autoPlaceRoom2DisplayOnPlay)
                    AlignRoom2Display();
            }
        }

        void Start()
        {
            SetPassageOpen(false);

            if (resetProgressOnStart && MuseumGameManager.Instance != null)
                MuseumGameManager.Instance.ResetProgress();

            lobbyRoom?.ActivateRoom();

            creditsScreen?.Hide();

            if (MuseumGameManager.Instance != null)
                MuseumGameManager.Instance.SetObjective(MuseumHudMessages.IntroObjective);

            SetPortalEnabled(false);

            if (introDialogue != null)
                introDialogue.onDialogueFinished.AddListener(HandleIntroFinished);

            if (MuseumGameManager.Instance != null)
            {
                MuseumGameManager.Instance.RoomCompleted += HandleRoomCompleted;
                MuseumGameManager.Instance.GameCompleted += HandleGameCompleted;
            }

            if (introDialogue != null)
                introDialogue.onDialogueFinished.AddListener(HandleFinalDialogueFinished);

            if (startDialogueAutomatically)
                BeginIntro();
        }

        void OnDestroy()
        {
            if (introDialogue != null)
                introDialogue.onDialogueFinished.RemoveListener(HandleIntroFinished);

            if (MuseumGameManager.Instance != null)
            {
                MuseumGameManager.Instance.RoomCompleted -= HandleRoomCompleted;
                MuseumGameManager.Instance.GameCompleted -= HandleGameCompleted;
            }

            if (introDialogue != null)
                introDialogue.onDialogueFinished.RemoveListener(HandleFinalDialogueFinished);
        }

        public void BeginIntro()
        {
            onIntroStarted?.Invoke();
            introDialogue?.BeginDialogue();
        }

        public void HandleIntroFinished()
        {
            if (introCompleted)
                return;

            introCompleted = true;

            if (MuseumGameManager.Instance != null)
                MuseumGameManager.Instance.SetObjective(MuseumHudMessages.AfterIntroObjective);

            SetPortalEnabled(true);
            SetPassageOpen(true);

            lobbyRoom?.MarkComplete();
            onIntroFinished?.Invoke();
        }

        private void SetPortalEnabled(bool value)
        {
            if (firstPortal != null)
                firstPortal.enabled = value;
        }

        private void HandleRoomCompleted(MuseumRoomId roomId)
        {
            if (roomId != MuseumRoomId.Reconstruction)
                return;

            if (MuseumGameManager.Instance != null)
                MuseumGameManager.Instance.SetObjective(MuseumHudMessages.Room2CompletedObjective);

        }

        private void HandleGameCompleted()
        {
            if (introDialogue == null)
                ResolveReferences();

            if (introDialogue == null)
            {
                Debug.LogWarning("[LobbyIntro] Could not find D. Pedro's dialogue for the final thank-you.", this);
                return;
            }

            introDialogue.oneShot = false;
            introDialogue.ConfigureDialogue(MuseumHudMessages.DomPedro, MuseumHudMessages.DomPedroThanksDialogue);
            finalDialogueEnabled = true;
            MuseumGameManager.Instance?.SetObjective(MuseumHudMessages.FinalObjective);
        }

        private void HandleFinalDialogueFinished()
        {
            if (!finalDialogueEnabled)
                return;

            MuseumGameManager.Instance?.SetObjective(MuseumHudMessages.Finished);
            MuseumHud.EnsureExists()?.SetStatus(MuseumHudMessages.Finished);

            if (creditsScreen == null)
                creditsScreen = CreditsScreen.EnsureExists();

            creditsScreen?.Show();
        }

        private void ResolveReferences()
        {
            if (creditsScreen == null)
                creditsScreen = CreditsScreen.EnsureExists();

            creditsScreen.Configure(creditsTeamMembers, creditsSupervisors, creditsLogos);

            if (lobbyRoom == null)
            {
                GameObject lobbyRoomObject = GameObject.Find("LobbyRoom");
                if (lobbyRoomObject != null)
                    lobbyRoom = lobbyRoomObject.GetComponent<MuseumRoom>();
            }

            if (introDialogue == null)
            {
                GameObject quadro = GameObject.Find("DPedro");
                if (quadro != null)
                    introDialogue = quadro.GetComponentInChildren<SimpleDialogueTrigger>();

                if (introDialogue == null)
                {
                    GameObject fallbackQuadro = GameObject.Find("QuadroDomPedro");
                    if (fallbackQuadro != null)
                        introDialogue = fallbackQuadro.GetComponent<SimpleDialogueTrigger>();
                }

                if (introDialogue == null)
                    introDialogue = FindAnyObjectByType<SimpleDialogueTrigger>();
            }

            if (introDialogue != null)
            {
                introDialogue.enabled = true;
                introDialogue.EnsureReady();
            }
        }

        private void ConfigureRoom2()
        {
            GameObject room2Root = GameObject.Find(room2RootName);
            if (room2Root == null)
                return;

            room2Room = room2Root.GetComponent<MuseumRoom>();
            if (room2Room == null)
                room2Room = room2Root.AddComponent<MuseumRoom>();

            room2Room.roomId = MuseumRoomId.Reconstruction;
            room2Room.roomObjective = MuseumHudMessages.Room2Objective;
            room2Room.activateOnStart = false;
            room2Room.awardsPlaqueOnComplete = true;

            GameObject puzzleBoard = GameObject.Find(puzzleBoardName);
            if (puzzleBoard == null)
                return;

            Transform legacyCanvas = puzzleBoard.transform.Find(legacyPuzzleCanvasName);
            if (legacyCanvas != null)
                legacyCanvas.gameObject.SetActive(false);

            puzzleManager = puzzleBoard.GetComponent<PuzzleManager>();
            if (puzzleManager == null)
                return;

            puzzleManager.scatterRadius = puzzleScatterRadius;

            puzzleManager.enabled = true;
        }

        [ContextMenu("Align Room 2 Display")]
        public void AlignRoom2Display()
        {
            GameObject room2Root = GameObject.Find(room2RootName);
            GameObject puzzleBoard = GameObject.Find(puzzleBoardName);
            if (room2Root == null || puzzleBoard == null)
                return;

            Transform wall = FindChildRecursive(room2Root.transform, room2PuzzleWallName);
            if (wall == null)
                return;

            PositionPuzzleBoardOnWall(puzzleBoard.transform, wall);
        }

        [ContextMenu("Capture Current Room 2 Display")]
        public void CaptureCurrentRoom2Display()
        {
            GameObject room2Root = GameObject.Find(room2RootName);
            GameObject puzzleBoard = GameObject.Find(puzzleBoardName);
            if (room2Root == null || puzzleBoard == null)
                return;

            Transform wall = FindChildRecursive(room2Root.transform, room2PuzzleWallName);
            if (wall == null)
                return;

            if (puzzleBoard.transform.parent != wall)
                puzzleBoard.transform.SetParent(wall, true);

            room2PuzzleLocalPosition = puzzleBoard.transform.localPosition;
            puzzleBoardEulerAngles = puzzleBoard.transform.localEulerAngles;
            puzzleBoardScale = puzzleBoard.transform.localScale;
        }

        private void SetPassageOpen(bool isOpen)
        {
            if (!openPassageToRoom2)
                return;

            GameObject lobbyRoot = GameObject.Find(lobbyBlockoutName);
            GameObject room2Root = GameObject.Find(room2RootName);

            SetBlockerState(lobbyRoot, lobbyDoorLeafName, !isOpen);
            SetBlockerState(room2Root, room2DoorLeafName, !isOpen);
        }

        private void PositionPlayerAtLobby()
        {
            GameObject player = GameObject.Find(playerName);
            GameObject lobbyRoot = GameObject.Find(lobbyBlockoutName);
            if (player == null || lobbyRoot == null)
                return;

            Transform marker = FindChildRecursive(lobbyRoot.transform, lobbySpawnMarkerName);
            if (marker == null)
                return;

            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;

            player.transform.position = marker.position + Vector3.up * playerSpawnHeight;
            player.transform.rotation = Quaternion.identity;

            if (controller != null)
                controller.enabled = true;
        }

        private void PositionPuzzleBoardOnWall(Transform puzzleBoard, Transform wall)
        {
            float boardHeight = GetPuzzleBoardHeight();
            Vector3 localPosition = room2PuzzleLocalPosition;

            
            
            localPosition.x -= puzzleBoardWidth * 0.5f;
            localPosition.y -= boardHeight * 0.5f;

            puzzleBoard.SetParent(wall, false);
            puzzleBoard.localPosition = localPosition;
            puzzleBoard.localRotation = Quaternion.Euler(puzzleBoardEulerAngles);
            puzzleBoard.localScale = puzzleBoardScale;
        }

        private float GetPuzzleBoardHeight()
        {
            if (puzzleManager != null && puzzleManager.paintingTexture != null)
            {
                float aspect = (float)puzzleManager.paintingTexture.width /
                               puzzleManager.paintingTexture.height;

                if (aspect > 0.0001f)
                    return puzzleBoardWidth / aspect;
            }

            return 1f;
        }

        private void SetBlockerState(GameObject rootObject, string childName, bool isVisibleAndSolid)
        {
            if (rootObject == null || string.IsNullOrWhiteSpace(childName))
                return;

            Transform child = FindChildRecursive(rootObject.transform, childName);
            if (child == null)
                return;

            Collider blocker = child.GetComponent<Collider>();
            if (blocker != null)
            {
                blocker.enabled = isVisibleAndSolid;
                blocker.isTrigger = !isVisibleAndSolid;
            }

            Renderer renderer = child.GetComponent<Renderer>();
            if (renderer != null)
                renderer.enabled = isVisibleAndSolid;
        }

        private Transform FindChildRecursive(Transform root, string targetName)
        {
            if (root.name == targetName)
                return root;

            for (int i = 0; i < root.childCount; i++)
            {
                Transform match = FindChildRecursive(root.GetChild(i), targetName);
                if (match != null)
                    return match;
            }

            return null;
        }
    }
}
