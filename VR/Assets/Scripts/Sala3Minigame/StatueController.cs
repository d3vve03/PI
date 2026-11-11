using System.Collections;
using UnityEngine;
using MuseumGame;

public class StatueController : MonoBehaviour
{
    [Header("Audio Clips")]
    [Tooltip("Clip played automatically when the player enters the room.")]
    public AudioClip entranceDialogue;
    [TextArea(2, 5)] public string entranceSubtitlePortuguese;
    [TextArea(2, 5)] public string entranceSubtitleEnglish;

    [Tooltip("Clip played when the player first interacts with the statue (starts the minigame).")]
    public AudioClip minigameIntroDialogue;
    [TextArea(2, 5)] public string minigameIntroSubtitlePortuguese;
    [TextArea(2, 5)] public string minigameIntroSubtitleEnglish;

    [Tooltip("Additional Camões line played after the introduction and before the minigame starts.")]
    public AudioClip autorretratoDialogue;
    [TextArea(2, 5)] public string autorretratoSubtitlePortuguese;
    [TextArea(2, 5)] public string autorretratoSubtitleEnglish;

    [Tooltip("Clip played when the player returns after solving the paintings.")]
    public AudioClip completionDialogue;
    [TextArea(2, 5)] public string completionSubtitlePortuguese;
    [TextArea(2, 5)] public string completionSubtitleEnglish;

    [Header("References")]
    public MinigameManager minigameManager;

    [Header("Interaction")]
    [Tooltip("How close (metres) the player must be to interact.")]
    public float interactionRange = 2.5f;

    [Tooltip("Layer mask for the player.")]
    public LayerMask playerLayer;

    [Header("HUD Feedback")]
    public bool showHudFeedback = true;


    public enum StatueState
    {
        Idle,            
        WaitingForFirstInteraction,
        MinigameActive,
        WaitingForFinalInteraction,
        Complete
    }

    public StatueState CurrentState { get; private set; } = StatueState.Idle;

    private AudioSource _audio;
    private bool _isPlaying = false;

    private void Awake()
    {
        _audio = GetComponent<AudioSource>();
        if (_audio == null)
            _audio = gameObject.AddComponent<AudioSource>();

        _audio.spatialBlend = 1f; 
        _audio.playOnAwake = false;
    }

    public void OnPlayerEnterRoom()
    {
        if (CurrentState != StatueState.Idle) return;

        CurrentState = StatueState.WaitingForFirstInteraction;
        StartCoroutine(PlayClipAndWait(entranceDialogue, entranceSubtitlePortuguese, entranceSubtitleEnglish));
        SetHudStatus(MuseumHudMessages.StatueEntrance);

        Debug.Log("[Statue] Entrance dialogue started. Waiting for first interaction.");
    }

    public void OnPaintingsSolved()
    {
        if (CurrentState != StatueState.MinigameActive) return;

        CurrentState = StatueState.WaitingForFinalInteraction;
        MuseumGameManager.Instance?.SetObjective(MuseumHudMessages.EchoesSequenceCompleteObjective);
        Debug.Log("[Statue] All paintings solved! Waiting for final interaction.");
    }


    public void Interact()
    {
        Debug.Log("[Statue] Interact() called. Current state: " + CurrentState);
        
        if (_isPlaying) return;

        switch (CurrentState)
        {
            case StatueState.WaitingForFirstInteraction:
                StartCoroutine(StartMinigameSequence());
                break;

            case StatueState.WaitingForFinalInteraction:
                StartCoroutine(CompleteMinigameSequence());
                break;

            default:
                Debug.Log("[Statue] Interaction attempted in state: " + CurrentState + " — ignored.");
                break;
        }
    }

    private IEnumerator StartMinigameSequence()
    {
        CurrentState = StatueState.MinigameActive;
        yield return PlayClipAndWait(minigameIntroDialogue, minigameIntroSubtitlePortuguese, minigameIntroSubtitleEnglish);
        yield return PlayClipAndWait(autorretratoDialogue, autorretratoSubtitlePortuguese, autorretratoSubtitleEnglish);

        minigameManager.BeginMinigame();
        Debug.Log("[Statue] Minigame intro done — minigame started.");
    }

    private IEnumerator CompleteMinigameSequence()
    {
        CurrentState = StatueState.Complete;
        yield return PlayClipAndWait(completionDialogue, completionSubtitlePortuguese, completionSubtitleEnglish);

        minigameManager.CompleteMinigame();
        Debug.Log("[Statue] Minigame complete!");
    }

    private IEnumerator PlayClipAndWait(AudioClip clip, string portugueseSubtitle, string englishSubtitle)
    {
        if (clip == null) yield break;

        _isPlaying = true;
        int playbackId = MuseumVoiceAudio.Play(_audio, clip, portugueseSubtitle, englishSubtitle);

        while (MuseumVoiceAudio.IsPlaying(_audio, playbackId))
            yield return null;

        _isPlaying = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }

    private void SetHudStatus(string message)
    {
        if (!showHudFeedback || string.IsNullOrWhiteSpace(message))
            return;

        MuseumHud.EnsureExists()?.SetStatus(message);
    }
}
