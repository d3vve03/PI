using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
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
        public string[] acknowledgements = null;
        public string closingMessage = "";

        [Header("Logos")]
        public Sprite[] logos;
        public float logoHeight = 88f;
        public float logoSpacing = 36f;
        public float logoMaxWidth = 220f;

        [Header("Placement")]
        public float distance = 1.35f;
        public float followSpeed = 10f;
        public bool keepInFrontOfCamera = true;

        [Header("Interaction")]
        public bool allowDismiss = true;
        public Key dismissKey = Key.Escape;

        [Header("Look")]
        public Color panelColor = new Color(0.018f, 0.022f, 0.032f, 0.97f);
        public Color titleColor = new Color(0.96f, 0.84f, 0.56f, 1f);
        public Color subtitleColor = new Color(0.75f, 0.8f, 0.88f, 1f);
        public Color headingColor = new Color(0.95f, 0.68f, 0.22f, 1f);
        public Color bodyColor = new Color(0.94f, 0.95f, 0.97f, 1f);
        public Color mutedColor = new Color(0.68f, 0.72f, 0.8f, 1f);

        private const float CanvasWidth = 1400f;
        private const float CanvasHeight = 1200f;

        private Canvas canvas;
        private bool built;
        private bool visible;

        private static bool English => MuseumLanguagePreference.Current == MuseumLanguage.English;
        private static string Loc(string portuguese, string english) => English ? english : portuguese;

        public static CreditsScreen EnsureExists()
        {
            CreditsScreen found = FindFirstObjectByType<CreditsScreen>();
            if (found != null)
                return found;

            GameObject host = new GameObject("VR_CreditsScreen");
            if (Application.isPlaying)
                DontDestroyOnLoad(host);

            return host.AddComponent<CreditsScreen>();
        }

        public void Configure(string[] team, string[] supervisorNames, Sprite[] logoSprites)
        {
            bool changed = false;

            if (team != null && team.Length > 0)
            {
                teamMembers = team;
                changed = true;
            }

            if (supervisorNames != null && supervisorNames.Length > 0)
            {
                supervisors = supervisorNames;
                changed = true;
            }

            if (logoSprites != null)
            {
                logos = logoSprites;
                changed = true;
            }

            if (!changed || canvas == null)
                return;

            bool wasVisible = visible;
            Destroy(canvas.gameObject);
            canvas = null;
            built = false;

            if (wasVisible)
                Show();
        }

        void Update()
        {
            if (!visible)
                return;

            if (allowDismiss &&
                dismissKey != Key.None &&
                Keyboard.current != null &&
                Keyboard.current[dismissKey].wasPressedThisFrame)
            {
                Hide();
                return;
            }

            if (keepInFrontOfCamera)
                PlaceInFrontOfCamera(false);
        }

        public void Show()
        {
            Build();

            if (canvas == null)
                return;

            visible = true;
            canvas.gameObject.SetActive(true);
            PlaceInFrontOfCamera(true);
        }

        public void Hide()
        {
            visible = false;

            if (canvas != null)
                canvas.gameObject.SetActive(false);
        }

        private void PlaceInFrontOfCamera(bool instant)
        {
            if (canvas == null)
                return;

            if (canvas.worldCamera == null)
                canvas.worldCamera = VRUiPlacement.ResolveCamera();

            VRUiPlacement.ConfigureWorldSpaceCanvas(canvas, new Vector2(CanvasWidth, CanvasHeight), 0.0007f, 310);
            VRUiPlacement.PlaceInFrontOfCamera(
                canvas.transform,
                distance,
                Vector2.zero,
                followSpeed,
                instant,
                avoidGeometry: false);
        }

        private void Build()
        {
            if (built || canvas != null)
                return;

            EnsureEventSystem();

            GameObject canvasObject = new GameObject(
                "CreditsCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(TrackedDeviceGraphicRaycaster));

            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = VRUiPlacement.ResolveCamera();
            canvas.overrideSorting = true;
            canvas.sortingOrder = 310;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(CanvasWidth, CanvasHeight);
            canvasRect.localScale = Vector3.one * 0.0007f;

            GameObject panel = CreateRectObject("CreditsPanel", canvasRect);
            Stretch(panel.GetComponent<RectTransform>());

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = panelColor;

            Outline panelOutline = panel.AddComponent<Outline>();
            panelOutline.effectColor = new Color(0f, 0f, 0f, 0.55f);
            panelOutline.effectDistance = new Vector2(3f, -3f);

            CreateImage(panel.transform, "TopAccent", headingColor, new Vector2(0f, 0f), new Vector2(CanvasWidth, 6f));
            CreateImage(panel.transform, "BottomAccent", headingColor, new Vector2(0f, CanvasHeight - 6f), new Vector2(CanvasWidth, 6f));

            Text titleText = CreateText(
                panel.transform,
                "Title",
                title,
                50,
                FontStyle.Bold,
                titleColor,
                TextAnchor.MiddleCenter,
                44f,
                new Vector2(1180f, 80f));

            AddShadow(titleText, new Color(0f, 0f, 0f, 0.45f), new Vector2(0f, -4f));

            CreateText(
                panel.transform,
                "MuseumName",
                museumName,
                21,
                FontStyle.Normal,
                subtitleColor,
                TextAnchor.MiddleCenter,
                112f,
                new Vector2(1180f, 36f));

            CreateImage(panel.transform, "HeaderDivider", new Color(headingColor.r, headingColor.g, headingColor.b, 0.55f),
                new Vector2(260f, 158f), new Vector2(880f, 2f));

            CreateText(
                panel.transform,
                "CreditsLabel",
                Loc("CRÉDITOS", "CREDITS"),
                23,
                FontStyle.Bold,
                headingColor,
                TextAnchor.MiddleCenter,
                182f,
                new Vector2(1180f, 36f));

            CreateText(
                panel.transform,
                "TeamHeading",
                Loc("EQUIPA", "TEAM"),
                17,
                FontStyle.Bold,
                mutedColor,
                TextAnchor.MiddleCenter,
                240f,
                new Vector2(1180f, 30f));

            Text teamText = CreateText(
                panel.transform,
                "TeamMembers",
                string.Join("\n", teamMembers),
                34,
                FontStyle.Normal,
                bodyColor,
                TextAnchor.UpperCenter,
                274f,
                new Vector2(1180f, 176f));
            teamText.lineSpacing = 1.15f;

            CreateText(
                panel.transform,
                "OrientationHeading",
                Loc("PROFESSORES ORIENTADORES", "SUPERVISING PROFESSORS"),
                17,
                FontStyle.Bold,
                mutedColor,
                TextAnchor.MiddleCenter,
                492f,
                new Vector2(1180f, 30f));

            Text supervisorsText = CreateText(
                panel.transform,
                "Supervisors",
                string.Join("\n", supervisors),
                20,
                FontStyle.Normal,
                bodyColor,
                TextAnchor.UpperCenter,
                528f,
                new Vector2(1180f, 112f));
            supervisorsText.lineSpacing = 1.12f;

            CreateText(
                panel.transform,
                "ThanksHeading",
                Loc("AGRADECIMENTOS", "ACKNOWLEDGEMENTS"),
                17,
                FontStyle.Bold,
                mutedColor,
                TextAnchor.MiddleCenter,
                710f,
                new Vector2(1180f, 30f));

            Text acknowledgementText = CreateText(
                panel.transform,
                "Acknowledgements",
                string.Join("\n", ResolveAcknowledgements()),
                20,
                FontStyle.Normal,
                subtitleColor,
                TextAnchor.UpperCenter,
                744f,
                new Vector2(1180f, 64f));
            acknowledgementText.lineSpacing = 1.1f;

            string message = string.IsNullOrWhiteSpace(closingMessage)
                ? Loc("Obrigado por jogar.", "Thank you for playing.")
                : closingMessage;

            Text closingText = CreateText(
                panel.transform,
                "ClosingMessage",
                message,
                28,
                FontStyle.Italic,
                titleColor,
                TextAnchor.MiddleCenter,
                844f,
                new Vector2(1180f, 48f));
            AddShadow(closingText, new Color(0f, 0f, 0f, 0.4f), new Vector2(0f, -3f));

            BuildLogoRow(panel.transform);

            CreateImage(panel.transform, "FooterDivider", new Color(headingColor.r, headingColor.g, headingColor.b, 0.4f),
                new Vector2(430f, 1052f), new Vector2(540f, 2f));

            if (allowDismiss)
                CreateDismissButton(panel.transform);

            built = true;
            canvasObject.SetActive(false);
        }

        private string[] ResolveAcknowledgements()
        {
            if (acknowledgements != null && acknowledgements.Length > 0)
                return acknowledgements;

            return English
                ? new[]
                {
                    "Museu Nacional Soares dos Reis",
                    "To everyone who made this experience possible."
                }
                : new[]
                {
                    "Museu Nacional Soares dos Reis",
                    "A todos os que tornaram esta experiência possível."
                };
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
                rect.anchoredPosition = new Vector2(cursor + width * 0.5f, -932f);
                rect.sizeDelta = new Vector2(width, logoHeight);

                Image image = logoObject.AddComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;

                cursor += width + logoSpacing;
            }
        }

        private void CreateDismissButton(Transform parent)
        {
            GameObject buttonObject = CreateRectObject("DismissButton", parent);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -1074f);
            rect.sizeDelta = new Vector2(300f, 60f);

            Image image = buttonObject.AddComponent<Image>();
            image.color = new Color(headingColor.r, headingColor.g, headingColor.b, 0.92f);

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(Hide);

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.96f, 0.88f, 1f);
            colors.pressedColor = new Color(0.85f, 0.72f, 0.5f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            Text label = CreateText(
                buttonObject.transform,
                "Label",
                Loc("Continuar", "Continue"),
                22,
                FontStyle.Bold,
                new Color(0.11f, 0.08f, 0.04f, 1f),
                TextAnchor.MiddleCenter,
                0f,
                new Vector2(300f, 60f));

            RectTransform labelRect = label.GetComponent<RectTransform>();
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
            Vector2 size)
        {
            GameObject textObject = CreateRectObject(name, parent);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -top);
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

        private static void AddShadow(Text text, Color color, Vector2 distance)
        {
            if (text == null)
                return;

            Shadow shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = distance;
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
            if (FindFirstObjectByType<EventSystem>() != null)
                return;

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(XRUIInputModule));
            eventSystemObject.GetComponent<XRUIInputModule>().enableXRInput = true;
        }
    }
}
