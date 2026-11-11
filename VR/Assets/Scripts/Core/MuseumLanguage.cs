using UnityEngine;

namespace MuseumGame
{
    public enum MuseumLanguage
    {
        Portuguese = 0,
        English = 1
    }

    public static class MuseumLanguagePreference
    {
        private const string PlayerPrefsKey = "MuseumGame.Language";
        private static MuseumLanguage current = MuseumLanguage.Portuguese;

        public static MuseumLanguage Current => current;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void LoadSavedLanguage()
        {
            current = PlayerPrefs.GetInt(PlayerPrefsKey, (int)MuseumLanguage.Portuguese) == (int)MuseumLanguage.English
                ? MuseumLanguage.English
                : MuseumLanguage.Portuguese;
        }

        public static void Set(MuseumLanguage language)
        {
            current = language;
            PlayerPrefs.SetInt(PlayerPrefsKey, (int)language);
            PlayerPrefs.Save();
        }
    }
}
