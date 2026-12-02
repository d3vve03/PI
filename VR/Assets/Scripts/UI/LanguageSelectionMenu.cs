using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using MuseumGame;

namespace MuseumGame.UI
{
    public class LanguageSelectionMenu : MonoBehaviour
    {
        [Header("Scene")]
        public string museumSceneName = "BasicScene";

        private MuseumLanguage selectedLanguage = MuseumLanguage.Portuguese;
        private Text selectionText;
        private bool menuBuilt;

        private void Awake()
        {
            if (FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>() == null)
                Debug.LogError("[LanguageSelectionMenu] The LanguageSelection scene must contain an XR Origin.", this);
        }

        private void Start()
        {
            BuildMenu();
        }

        private void Update()
        {
            if (Keyboard.current == null)
                return;

            if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame)
                ChooseLanguage(MuseumLanguage.Portuguese);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame)
                ChooseLanguage(MuseumLanguage.English);
            else if ((Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame) && menuBuilt)
                StartMuseum();
        }

        private void BuildMenu()
        {
            if (menuBuilt)
                return;

            Camera menuCamera = Camera.main;
            if (menuCamera == null)
            {
                Debug.LogError("[LanguageSelectionMenu] The XR Origin prefab must contain a camera tagged MainCamera.", this);
                return;
            }

            EnsureEventSystem();

            GameObject canvasObject = new GameObject("LanguageSelectionCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(TrackedDeviceGraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = menuCamera;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(1100f, 720f);
            canvasRect.localScale = Vector3.one * 0.001f;
            canvasRect.SetParent(menuCamera.transform, false);
            canvasRect.localPosition = new Vector3(0f, 0f, 1.45f);
            canvasRect.localRotation = Quaternion.identity;

            GameObject panel = new GameObject("LanguageSelectionPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasRect, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            Stretch(panelRect);
            panel.GetComponent<Image>().color = new Color(0.91f, 0.85f, 0.76f, 0.98f);

            CreateText(panel.transform, "MuseumTitle", "ESCAPE THE MUSEUM\nMuseu Nacional Soares dos Reis", 54, new Vector2(0f, 205f), new Vector2(980f, 100f), new Color(0.29f, 0.17f, 0.11f));
            CreateText(panel.transform, "LanguagePrompt", "Escolhe o idioma / Choose your language", 32, new Vector2(0f, 100f), new Vector2(980f, 70f), new Color(0.22f, 0.15f, 0.11f));

            CreateButton(panel.transform, "Português", new Vector2(0f, -5f), () => ChooseLanguage(MuseumLanguage.Portuguese), new Color(0.78f, 0.68f, 0.56f));
            CreateButton(panel.transform, "English", new Vector2(0f, -105f), () => ChooseLanguage(MuseumLanguage.English), new Color(0.78f, 0.68f, 0.56f));

            selectionText = CreateText(panel.transform, "SelectedLanguage", "", 23, new Vector2(0f, -205f), new Vector2(980f, 48f), new Color(0.38f, 0.25f, 0.17f));
            CreateButton(panel.transform, "Iniciar / Start", new Vector2(0f, -285f), StartMuseum, new Color(0.43f, 0.28f, 0.18f, 1f));

            selectedLanguage = MuseumLanguagePreference.Current;
            RefreshSelectionText();
            menuBuilt = true;
        }

        private void EnsureEventSystem()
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

        private Text CreateText(Transform parent, string objectName, string content, int fontSize, Vector2 position, Vector2 size, Color color)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private void CreateButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action, Color? color = null)
        {
            GameObject buttonObject = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(520f, 76f);

            Image image = buttonObject.GetComponent<Image>();
            image.color = color ?? new Color(0.78f, 0.68f, 0.56f, 1f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            Text text = CreateText(buttonObject.transform, "Label", label, 30, Vector2.zero, rect.sizeDelta, new Color(0.22f, 0.15f, 0.11f));
            text.raycastTarget = false;
        }

        private void ChooseLanguage(MuseumLanguage language)
        {
            selectedLanguage = language;
            MuseumLanguagePreference.Set(language);
            RefreshSelectionText();
        }

        private void RefreshSelectionText()
        {
            if (selectionText == null)
                return;

            selectionText.text = selectedLanguage == MuseumLanguage.English
                ? "Selected language: English"
                : "Idioma selecionado: Português";
        }

        private void StartMuseum()
        {
            MuseumLanguagePreference.Set(selectedLanguage);
            SceneManager.LoadScene(museumSceneName);
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
