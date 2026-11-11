using UnityEngine;

namespace MuseumGame
{
    /// <summary>Ensures museum voice lines and clues do not play over one another.</summary>
    public static class MuseumVoiceAudio
    {
        private static AudioSource currentSource;
        private static int currentPlaybackId;
        private static string currentCaption;

        public static int Play(AudioSource source, AudioClip clip, string portugueseSubtitle = null, string englishSubtitle = null)
        {
            if (source == null || clip == null)
                return -1;

            ClearCaption();
            if (currentSource != null)
                currentSource.Stop();

            currentPlaybackId++;
            currentSource = source;
            source.Stop();
            source.clip = clip;
            source.Play();

            string subtitle = MuseumLanguagePreference.Current == MuseumLanguage.English
                ? englishSubtitle
                : portugueseSubtitle;
            if (!string.IsNullOrWhiteSpace(subtitle))
            {
                currentCaption = subtitle;
                MuseumHud.EnsureExists()?.SetSubtitle(subtitle);
            }

            return currentPlaybackId;
        }

        public static bool IsPlaying(AudioSource source, int playbackId)
        {
            if (playbackId < 0 || playbackId != currentPlaybackId || currentSource != source)
                return false;

            if (source != null && source.isPlaying)
                return true;

            currentSource = null;
            ClearCaption();
            return false;
        }

        private static void ClearCaption()
        {
            if (!string.IsNullOrWhiteSpace(currentCaption))
                MuseumHud.Instance?.ClearSubtitleIfCurrent(currentCaption);

            currentCaption = null;
        }
    }
}
