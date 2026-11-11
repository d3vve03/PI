using UnityEngine;

namespace MuseumGame
{
    /// <summary>Ensures museum voice lines and clues do not play over one another.</summary>
    public static class MuseumVoiceAudio
    {
        private static AudioSource currentSource;
        private static int currentPlaybackId;

        public static int Play(AudioSource source, AudioClip clip)
        {
            if (source == null || clip == null)
                return -1;

            if (currentSource != null)
                currentSource.Stop();

            currentPlaybackId++;
            currentSource = source;
            source.Stop();
            source.clip = clip;
            source.Play();
            return currentPlaybackId;
        }

        public static bool IsPlaying(AudioSource source, int playbackId)
        {
            return playbackId >= 0 &&
                   playbackId == currentPlaybackId &&
                   currentSource == source &&
                   source != null &&
                   source.isPlaying;
        }
    }
}
