using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using MuseumGame;
using MuseumGame.UI;

using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace MuseumGame.Narrative
{
    public class SimpleDialogueTrigger : MonoBehaviour
    {
        [Header("Dialogue")]
        public string speakerName = MuseumHudMessages.DomPedro;
        public string[] dialogueLines;
        private string[] lines => dialogueLines != null && dialogueLines.Length > 0
            ? dialogueLines
            : MuseumHudMessages.DomPedroIntroduction;

        [Header("UI")]
        public GameObject dialoguePanel;
        public Text speakerText;
        public Text bodyText;
        public Text promptText;
        public Text interactionHintText;

        [Header("Look")]
        public bool autoResolveUiReferences = true;
        public bool autoStyleDialogue = true;
        public Color panelColor = new Color(0.06f, 0.08f, 0.12f, 0.88f);
        public Color speakerColor = new Color(0.96f, 0.84f, 0.56f, 1f);
        public Color bodyColor = new Color(0.96f, 0.97f, 0.98f, 1f);
        public Color promptColor = new Color(0.75f, 0.8f, 0.88f, 1f);
        public Color interactionHintColor = new Color(0.98f, 0.98f, 1f, 0.96f);

        [Header("VR Placement")]
        public bool keepUiInFrontOfCamera = true;
        public float uiDistance = 1f;
        public Vector2 uiOffset = new Vector2(0f, -0.1f);
        public float uiFollowSpeed = 8f;

        [Header("Interaction")]
        public string playerTag = "Player";
        public bool requirePlayerTrigger = true;
        public Key keyboardInteractKey = Key.G;
        public float keyboardActivationDistance = 5f;
        public float xrActivationDistance;
        public bool interactionAllowed = true;
        public bool oneShot = true;

        [Header("Room")]
        public MuseumRoom linkedRoom;
        public bool completeRoomAfterDialogue;

        [Header("Events")]
        public UnityEvent onDialogueStarted = new UnityEvent();
        public UnityEvent onDialogueFinished = new UnityEvent();

        private int currentLineIndex;
        private bool dialogueOpen;
        private bool playerInside;
        private bool hasFinishedOnce;
        private bool interactionHudHintVisible;
        private Transform playerTransform;

        void Awake()
        {
            EnsureReady();
        }

        void Start()
        {
            EnsureReady();

            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            
            XRSimpleInteractable interactable = GetComponent<XRSimpleInteractable>();
            if (interactable == null)
                interactable = gameObject.AddComponent<XRSimpleInteractable>();
            interactable.selectEntered.AddListener(OnXRInteract);
        }

        
        private void OnXRInteract(SelectEnterEventArgs args)
        {
            Debug.Log($"[SimpleDialogueTrigger] OnXRInteract triggered by VR Laser on {gameObject.name}!");

            if (!interactionAllowed && !dialogueOpen)
                return;

            if (xrActivationDistance > 0f && !IsPlayerWithinDistance(xrActivationDistance))
                return;
            
            
            
            if (!dialogueOpen) BeginDialogue();
            else AdvanceDialogue();
        }

        void OnEnable()
        {
            EnsureReady();

            if (dialoguePanel != null && !dialogueOpen)
                dialoguePanel.SetActive(false);
        }

        void Update()
        {
            bool canInteract = CanInteractWithPlayer();
            bool keyboardPressed = keyboardInteractKey != Key.None &&
                                   Keyboard.current != null &&
                                   Keyboard.current[keyboardInteractKey].wasPressedThisFrame;

            if (keyboardPressed && (dialogueOpen || (interactionAllowed && canInteract)))
            {
                if (!dialogueOpen)
                    BeginDialogue();
                else
                    AdvanceDialogue();
            }

            RefreshInteractionHint();

            if (keepUiInFrontOfCamera && dialoguePanel != null && dialogueOpen)
            {
                Canvas canvas = dialoguePanel.GetComponentInParent<Canvas>();
                ConfigureDialogueCanvas(canvas, false);
            }
        }

        void OnDisable()
        {
            ClearInteractionHudHint();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(playerTag))
            {
                playerInside = true;
                playerTransform = other.transform;
                RefreshInteractionHint();
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag(playerTag))
            {
                playerInside = false;
                RefreshInteractionHint();
            }
        }

        public void BeginDialogue()
        {
            Debug.Log($"[SimpleDialogueTrigger] BeginDialogue called on {gameObject.name}");

            if (oneShot && hasFinishedOnce)
            {
                RefreshInteractionHint();
                return;
            }

            if (lines == null || lines.Length == 0)
            {
                Debug.Log("[SimpleDialogueTrigger] Aborting: No dialogue lines configured.");
                return;
            }

            currentLineIndex = 0;
            dialogueOpen = true;

            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(true);
                EnsureCanvasIsWorldSpace();
                Debug.Log($"[SimpleDialogueTrigger] Activated dialogue panel at: {dialoguePanel.transform.position}");
            }
            else
            {
                Debug.LogError("[SimpleDialogueTrigger] CRITICAL ERROR: dialoguePanel is null!");
            }

            if (speakerText != null)
                speakerText.text = string.IsNullOrWhiteSpace(speakerName)
                    ? MuseumHudMessages.DomPedro
                    : speakerName;

            if (promptText != null)
                promptText.text = MuseumHudMessages.DialogueContinue;

            RefreshInteractionHint();
            ShowLine();
            onDialogueStarted?.Invoke();
            Debug.Log($"[SimpleDialogueTrigger] Dialogue successfully opened. Displaying line 0: {lines[0]}");
        }

        private void EnsureCanvasIsWorldSpace()
        {
            if (dialoguePanel == null) return;
            Canvas canvas = dialoguePanel.GetComponentInParent<Canvas>();
            ConfigureDialogueCanvas(canvas, true);
        }

        private void ConfigureDialogueCanvas(Canvas canvas, bool snap)
        {
            if (canvas == null)
                return;

            VRUiPlacement.ConfigureWorldSpaceCanvas(canvas, new Vector2(1200f, 620f), 0.00105f, 220);

            if (keepUiInFrontOfCamera)
                VRUiPlacement.PlaceInFrontOfCamera(canvas.transform, uiDistance, uiOffset, uiFollowSpeed, snap);
        }

        public void AdvanceDialogue()
        {
            if (!dialogueOpen)
                return;

            currentLineIndex++;

            if (currentLineIndex >= lines.Length)
            {
                FinishDialogue();
                return;
            }

            ShowLine();
        }

        public void FinishDialogue()
        {
            dialogueOpen = false;
            hasFinishedOnce = true;

            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            if (completeRoomAfterDialogue && linkedRoom != null)
                linkedRoom.MarkComplete();

            RefreshInteractionHint();
            onDialogueFinished?.Invoke();
        }

        private void ShowLine()
        {
            if (bodyText != null)
                bodyText.text = lines[currentLineIndex];
        }

        public void EnsureReady()
        {
            ResolveUiReferences();
            ApplyDialogueStyling();
            RefreshInteractionHint();
        }

        public void ConfigureDialogue(string newSpeakerName, string[] newLines, bool resetOneShot = true)
        {
            if (dialogueOpen)
                FinishDialogue();

            speakerName = newSpeakerName;
            dialogueLines = newLines;
            if (resetOneShot)
                hasFinishedOnce = false;

            RefreshInteractionHint();
        }

        private void ResolveUiReferences()
        {
            if (!autoResolveUiReferences)
                return;

            if (dialoguePanel == null)
            {
                GameObject panel = GameObject.Find("DialoguePanel");
                if (panel == null)
                {
                    
                    GameObject canvasObj = new GameObject("VR_DialogueCanvas");
                    Canvas canvas = canvasObj.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.WorldSpace;
                    canvasObj.AddComponent<GraphicRaycaster>();
                    
                    RectTransform canvasRect = canvas.GetComponent<RectTransform>();
                    canvasRect.sizeDelta = new Vector2(1200f, 620f);
                    canvasRect.localScale = Vector3.one * 0.00105f;
                    
                    panel = new GameObject("DialoguePanel");
                    panel.transform.SetParent(canvasObj.transform, false);
                    panel.AddComponent<Image>();
                    
                    Debug.Log("[SimpleDialogueTrigger] Auto-generated missing VR_DialogueCanvas.");
                }
                dialoguePanel = panel;
            }

            if (speakerText == null)
            {
                GameObject speaker = GameObject.Find("SpeakerText");
                if (speaker == null && dialoguePanel != null)
                {
                    speaker = new GameObject("SpeakerText");
                    speaker.transform.SetParent(dialoguePanel.transform, false);
                    speakerText = speaker.AddComponent<Text>();
                    speakerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                else if (speaker != null)
                {
                    speakerText = speaker.GetComponent<Text>();
                }
            }

            if (bodyText == null)
            {
                GameObject body = GameObject.Find("BodyText");
                if (body == null && dialoguePanel != null)
                {
                    body = new GameObject("BodyText");
                    body.transform.SetParent(dialoguePanel.transform, false);
                    bodyText = body.AddComponent<Text>();
                    bodyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                else if (body != null)
                {
                    bodyText = body.GetComponent<Text>();
                }
            }

            if (promptText == null && dialoguePanel != null)
            {
                Transform promptTransform = dialoguePanel.transform.Find("PromptText");
                if (promptTransform != null)
                    promptText = promptTransform.GetComponent<Text>();
            }

            if (dialoguePanel != null)
                ConfigureDialogueCanvas(dialoguePanel.GetComponentInParent<Canvas>(), true);
        }

        private void ApplyDialogueStyling()
        {
            if (!autoStyleDialogue)
                return;

            if (dialoguePanel != null)
            {
                Image panelImage = dialoguePanel.GetComponent<Image>();
                if (panelImage != null)
                    panelImage.color = new Color(0.04f, 0.05f, 0.07f, 0.86f);

                RectTransform panelRect = dialoguePanel.GetComponent<RectTransform>();
                if (panelRect != null)
                {
                    panelRect.anchorMin = new Vector2(0.5f, 0f);
                    panelRect.anchorMax = new Vector2(0.5f, 0f);
                    panelRect.pivot = new Vector2(0.5f, 0f);
                    panelRect.anchoredPosition = new Vector2(0f, 44f);
                    panelRect.sizeDelta = new Vector2(1040f, 300f);
                }

                Outline panelOutline = dialoguePanel.GetComponent<Outline>();
                if (panelOutline == null)
                    panelOutline = dialoguePanel.AddComponent<Outline>();
                panelOutline.effectColor = new Color(0f, 0f, 0f, 0.35f);
                panelOutline.effectDistance = new Vector2(2f, -2f);

                Shadow panelShadow = dialoguePanel.GetComponent<Shadow>();
                if (panelShadow == null)
                    panelShadow = dialoguePanel.AddComponent<Shadow>();
                panelShadow.effectColor = new Color(0f, 0f, 0f, 0.3f);
                panelShadow.effectDistance = new Vector2(0f, -8f);
            }

            if (speakerText != null)
            {
                speakerText.color = speakerColor;
                speakerText.fontSize = 32;
                speakerText.alignment = TextAnchor.UpperLeft;

                RectTransform rect = speakerText.GetComponent<RectTransform>();
                if (rect != null)
                {
                    rect.anchorMin = new Vector2(0f, 1f);
                    rect.anchorMax = new Vector2(1f, 1f);
                    rect.pivot = new Vector2(0.5f, 1f);
                    rect.anchoredPosition = new Vector2(0f, -24f);
                    rect.sizeDelta = new Vector2(-64f, 44f);
                }
            }

            if (bodyText != null)
            {
                bodyText.color = bodyColor;
                bodyText.fontSize = 28;
                bodyText.alignment = TextAnchor.UpperLeft;
                bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
                bodyText.verticalOverflow = VerticalWrapMode.Overflow;

                RectTransform rect = bodyText.GetComponent<RectTransform>();
                if (rect != null)
                {
                    rect.anchorMin = new Vector2(0f, 0f);
                    rect.anchorMax = new Vector2(1f, 1f);
                    rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.anchoredPosition = new Vector2(0f, -6f);
                    rect.sizeDelta = new Vector2(-64f, -124f);
                }
            }

            EnsurePromptText();
        }

        private void EnsurePromptText()
        {
            if (dialoguePanel == null)
                return;

            if (promptText == null)
            {
                GameObject prompt = new GameObject("PromptText");
                prompt.transform.SetParent(dialoguePanel.transform, false);
                promptText = prompt.AddComponent<Text>();
                promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            promptText.text = MuseumHudMessages.DialogueContinue;
            promptText.color = promptColor;
            promptText.fontSize = 22;
            promptText.alignment = TextAnchor.LowerRight;
            promptText.horizontalOverflow = HorizontalWrapMode.Overflow;
            promptText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rect = promptText.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0f, 0f);
                rect.anchorMax = new Vector2(1f, 0f);
                rect.pivot = new Vector2(0.5f, 0f);
                rect.anchoredPosition = new Vector2(0f, 18f);
                rect.sizeDelta = new Vector2(-56f, 30f);
            }
        }

        private void RefreshInteractionHint()
        {
            bool isDomPedroDialogue = speakerName == MuseumHudMessages.DomPedro &&
                                      gameObject.name == "QuadroDomPedro";
            bool showHint = isDomPedroDialogue && !dialogueOpen &&
                            (!oneShot || !hasFinishedOnce) && CanInteractWithPlayer();
            if (showHint && !interactionHudHintVisible)
            {
                MuseumHud.EnsureExists()?.SetStatus(MuseumHudMessages.DialogueInteract, autoHide: false);
                interactionHudHintVisible = true;
            }
            else if (!showHint)
            {
                ClearInteractionHudHint();
            }

        }

        private void ClearInteractionHudHint()
        {
            if (!interactionHudHintVisible)
                return;

            MuseumHud.Instance?.ClearStatusIfCurrent(MuseumHudMessages.DialogueInteract);
            interactionHudHintVisible = false;
        }

        private bool CanInteractWithPlayer()
        {
            return interactionAllowed && (!requirePlayerTrigger || playerInside || IsPlayerCloseEnoughForKeyboard());
        }

        private bool IsPlayerCloseEnoughForKeyboard()
        {
            return IsPlayerWithinDistance(keyboardActivationDistance);
        }

        private bool IsPlayerWithinDistance(float distance)
        {
            if (distance <= 0f)
                return false;

            Transform target = ResolvePlayerTransform();
            return target != null && Vector3.Distance(target.position, transform.position) <= distance;
        }

        private Transform ResolvePlayerTransform()
        {
            if (playerTransform != null)
                return playerTransform;

            GameObject player = GameObject.FindGameObjectWithTag(playerTag);
            if (player != null)
            {
                playerTransform = player.transform;
                return playerTransform;
            }

            Camera camera = VRUiPlacement.ResolveCamera();
            if (camera != null)
                return camera.transform;

            return null;
        }

        void OnDestroy()
        {
            XRSimpleInteractable interactable = GetComponent<XRSimpleInteractable>();
            if (interactable != null)
                interactable.selectEntered.RemoveListener(OnXRInteract);
        }
    }
}
