using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace MuseumGame.UI
{
    public class CreditsScreen : MonoBehaviour
    {
        [Header("Content")]
        public string title = "ESCAPE THE MUSEUM";
        public string museumName = "Museu Nacional Soares dos Reis";
        public string[] teamMembers =
        {
            "Ana Sousa",
            "Arthur Teixeira",
            "Gustavo Teixeira",
            "João Silva"
        };
        public string[] supervisors =
        {
            "António Coelho",
            "Maria van Zeller",
            "Mariana Magalhães"
        };
        public string closingMessage = "";

        [Header("Logos")]
        public Sprite[] logos;
        public float logoHeight = 80f;
        public float logoSpacing = 32f;
        public float logoMaxWidth = 200f;

        [Header("Scenes")]
        public string continueSceneName = "LanguageSelection";
        public string restartSceneName = "BasicScene";

        [Header("Placement")]
        public float distance = 1.45f;

        [Header("Look")]
        public Color panelColor = new Color(0.91f, 0.85f, 0.76f, 0.98f);
        public Color titleColor = new Color(0.29f, 0.17f, 0.11f, 1f);
        public Color subtitleColor = new Color(0.22f, 0.15f, 0.11f, 1f);
        public Color headingColor = new Color(0.43f, 0.28f, 0.18f, 1f);
        public Color bodyColor = new Color(0.22f, 0.15f, 0.11f, 1f);
        public Color mutedColor = new Color(0.38f, 0.25f, 0.17f, 1f);
        public Color buttonColor = new Color(0.78f, 0.68f, 0.56f, 1f);
        public Color buttonTextColor = new Color(0.22f, 0.15f, 0.11f, 1f);

        private const float CanvasWidth = 1100f;
        private const float CanvasHeight = 960f;

        private const int TitleSize = 54;
        private const int LabelSize = 32;
        private const int HeadingSize = 30;
        private const int BodySize = 23;
        private const int ClosingSize = 23;
        private const int ButtonSize = 30;

        private Canvas canvas;
        private bool built;
        private bool visible;

        private static bool English => MuseumLanguagePreference.Current == MuseumLanguage.English;
        private static string Loc(string portuguese, string english) => English ? english : portuguese;

        void Start()
        {
            CleanupPersistentGameObjects();
            FreezePlayer();
            Show();
        }

        void Update()
        {
            if (!visible)
                return;

            if (Keyboard.current == null)
                return;

            if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame)
                ContinueToMenu();
            else if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame)
                RestartGame();
            else if (Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame)
                ExitGame();
            else if (Keyboard.current.escapeKey.wasPressedThisFrame
                || Keyboard.current.enterKey.wasPressedThisFrame
                || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
                ContinueToMenu();
        }

        public void Show()
        {
            Build();

            if (canvas == null)
                return;

            visible = true;
            canvas.gameObject.SetActive(true);
        }

        public void Hide()
        {
            visible = false;

            if (canvas != null)
                canvas.gameObject.SetActive(false);
        }

        public void ContinueToMenu()
        {
            if (string.IsNullOrWhiteSpace(continueSceneName))
            {
                Hide();
                return;
            }

            SceneManager.LoadScene(continueSceneName);
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(restartSceneName);
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static void CleanupPersistentGameObjects()
        {
            if (MuseumHud.Instance != null)
                Destroy(MuseumHud.Instance.gameObject);

            if (MuseumGameManager.Instance != null)
                Destroy(MuseumGameManager.Instance.gameObject);
        }

        private static void FreezePlayer()
        {
            XROrigin origin = FindFirstObjectByType<XROrigin>();
            if (origin == null)
                return;

            foreach (LocomotionProvider provider in origin.GetComponentsInChildren<LocomotionProvider>(true))
                provider.enabled = false;
        }

        private void Build()
        {
            if (built || canvas != null)
                return;

            EnsureEventSystem();

            Camera viewCamera = VRUiPlacement.ResolveCamera();
            if (viewCamera == null)
            {
                Debug.LogError("[CreditsScreen] The Credits scene needs a camera. Add an XR Origin to the scene.", this);
                return;
            }

            GameObject canvasObject = new GameObject(
                "CreditsCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(GraphicRaycaster),
                typeof(TrackedDeviceGraphicRaycaster));

            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = viewCamera;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(CanvasWidth, CanvasHeight);
            canvasRect.localScale = Vector3.one * 0.001f;
            canvasRect.SetParent(viewCamera.transform, false);
            canvasRect.localPosition = new Vector3(0f, 0f, distance);
            canvasRect.localRotation = Quaternion.identity;

            GameObject panel = CreateRectObject("CreditsPanel", canvasRect);
            Stretch(panel.GetComponent<RectTransform>());

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColor;

            string header = string.IsNullOrWhiteSpace(museumName)
                ? title
                : $"{title}\n{museumName}";

            CreateText(
                panel.transform,
                "Title",
                header,
                TitleSize,
                FontStyle.Normal,
                titleColor,
                TextAnchor.MiddleCenter,
                24f,
                new Vector2(980f, 132f));

            CreateText(
                panel.transform,
                "CreditsLabel",
                Loc("CRÉDITOS", "CREDITS"),
                LabelSize,
                FontStyle.Normal,
                subtitleColor,
                TextAnchor.MiddleCenter,
                158f,
                new Vector2(980f, 40f));

            CreateImage(
                panel.transform,
                "HeaderDivider",
                new Color(headingColor.r, headingColor.g, headingColor.b, 0.35f),
                new Vector2(140f, 204f),
                new Vector2(820f, 2f));

            CreateText(
                panel.transform,
                "TeamHeading",
                Loc("EQUIPA", "TEAM"),
                HeadingSize,
                FontStyle.Bold,
                mutedColor,
                TextAnchor.MiddleCenter,
                271f,
                new Vector2(980f, 36f));

            int teamCount = teamMembers?.Length ?? 0;
            int teamLeftCount = Mathf.CeilToInt(teamCount * 0.5f);

            Text teamLeft = CreateText(
                panel.transform,
                "TeamMembersLeft",
                JoinRange(teamMembers, 0, teamLeftCount),
                BodySize,
                FontStyle.Normal,
                bodyColor,
                TextAnchor.UpperCenter,
                319f,
                new Vector2(460f, 80f),
                -110f);
            teamLeft.lineSpacing = 1.1f;

            Text teamRight = CreateText(
                panel.transform,
                "TeamMembersRight",
                JoinRange(teamMembers, teamLeftCount, teamCount),
                BodySize,
                FontStyle.Normal,
                bodyColor,
                TextAnchor.UpperCenter,
                319f,
                new Vector2(460f, 80f),
                110f);
            teamRight.lineSpacing = 1.1f;

            CreateText(
                panel.transform,
                "OrientationHeading",
                Loc("PROFESSORES ORIENTADORES", "SUPERVISING PROFESSORS"),
                HeadingSize,
                FontStyle.Bold,
                mutedColor,
                TextAnchor.MiddleCenter,
                425f,
                new Vector2(980f, 36f));

            Text supervisorsText = CreateText(
                panel.transform,
                "Supervisors",
                string.Join("\n", supervisors),
                BodySize,
                FontStyle.Normal,
                bodyColor,
                TextAnchor.UpperCenter,
                473f,
                new Vector2(980f, 120f));
            supervisorsText.lineSpacing = 1.1f;

            string message = string.IsNullOrWhiteSpace(closingMessage)
                ? Loc("Obrigado por jogar.", "Thank you for playing.")
                : closingMessage;

            CreateText(
                panel.transform,
                "ClosingMessage",
                message,
                ClosingSize,
                FontStyle.Italic,
                titleColor,
                TextAnchor.MiddleCenter,
                609f,
                new Vector2(980f, 40f));

            BuildLogoRow(panel.transform);

            CreateImage(
                panel.transform,
                "FooterDivider",
                new Color(headingColor.r, headingColor.g, headingColor.b, 0.35f),
                new Vector2(140f, 832f),
                new Vector2(820f, 2f));

            CreateActionButtons(panel.transform);

            built = true;
            canvasObject.SetActive(false);
        }

        private static string JoinRange(string[] values, int start, int end)
        {
            if (values == null || values.Length == 0)
                return string.Empty;

            start = Mathf.Clamp(start, 0, values.Length);
            end = Mathf.Clamp(end, start, values.Length);

            return end <= start
                ? string.Empty
                : string.Join("\n", values, start, end - start);
        }

        private void BuildLogoRow(Transform parent)
        {
            if (logos == null || logos.Length == 0)
                return;

            float[] widths = new float[logos.Length];
            float totalWidth = logoSpacing * (logos.Length - 1);

            for (int i = 0; i < logos.Length; i++)
            {
                Sprite sprite = logos[i];
                if (sprite == null)
                    continue;

                float aspect = sprite.rect.height > 0.0001f
                    ? sprite.rect.width / sprite.rect.height
                    : 1f;

                widths[i] = Mathf.Min(logoHeight * aspect, logoMaxWidth);
                totalWidth += widths[i];
            }

            float cursor = -totalWidth * 0.5f;

            for (int i = 0; i < logos.Length; i++)
            {
                Sprite sprite = logos[i];
                if (sprite == null)
                    continue;

                float width = widths[i];
                GameObject logoObject = CreateRectObject($"Logo_{i + 1}", parent);
                RectTransform rect = logoObject.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(cursor + width * 0.5f, -685f);
                rect.sizeDelta = new Vector2(width, logoHeight);

                Image image = logoObject.AddComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;

                cursor += width + logoSpacing;
            }
        }

        private void CreateActionButtons(Transform parent)
        {
            CreateActionButton(parent, "ContinueButton", Loc("Continuar", "Continue"), ContinueToMenu, -324f);
            CreateActionButton(parent, "RestartButton", Loc("Jogar de novo", "Play again"), RestartGame, 0f);
            CreateActionButton(parent, "ExitButton", Loc("Sair", "Exit"), ExitGame, 324f);
        }

        private void CreateActionButton(
            Transform parent,
            string objectName,
            string label,
            UnityEngine.Events.UnityAction action,
            float x)
        {
            GameObject buttonObject = new GameObject(
                objectName,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(x, -848f);
            rect.sizeDelta = new Vector2(300f, 76f);

            Image image = buttonObject.GetComponent<Image>();
            image.color = buttonColor;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            Text text = CreateText(
                buttonObject.transform,
                "Label",
                label,
                ButtonSize,
                FontStyle.Normal,
                buttonTextColor,
                TextAnchor.MiddleCenter,
                0f,
                new Vector2(300f, 76f));

            RectTransform labelRect = text.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.pivot = new Vector2(0.5f, 0.5f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            labelRect.anchoredPosition = Vector2.zero;
        }

        private static GameObject CreateRectObject(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            gameObject.transform.SetParent(parent, false);
            return gameObject;
        }

        private static Image CreateImage(Transform parent, string name, Color color, Vector2 topLeftPosition, Vector2 size)
        {
            GameObject imageObject = CreateRectObject(name, parent);
            RectTransform rect = imageObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(topLeftPosition.x, -topLeftPosition.y);
            rect.sizeDelta = size;

            Image image = imageObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text CreateText(
            Transform parent,
            string name,
            string content,
            int fontSize,
            FontStyle fontStyle,
            Color color,
            TextAnchor alignment,
            float top,
            Vector2 size,
            float x = 0f)
        {
            GameObject textObject = CreateRectObject(name, parent);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(x, -top);
            rect.sizeDelta = size;

            Text text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            if (rect == null)
                return;

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void EnsureEventSystem()
        {
            EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(XRUIInputModule));
                eventSystem = eventSystemObject.GetComponent<EventSystem>();
            }

            XRUIInputModule inputModule = eventSystem.GetComponent<XRUIInputModule>();
            if (inputModule == null)
            {
                BaseInputModule existingModule = eventSystem.currentInputModule;
                if (existingModule != null)
                    Destroy(existingModule);

                inputModule = eventSystem.gameObject.AddComponent<XRUIInputModule>();
            }

            inputModule.enableXRInput = true;
            inputModule.enableMouseInput = true;
            inputModule.enableGamepadInput = true;
            inputModule.enableBuiltinActionsAsFallback = true;
        }
    }
}
