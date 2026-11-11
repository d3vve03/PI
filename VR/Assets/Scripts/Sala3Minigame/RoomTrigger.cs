using UnityEngine;
using MuseumGame;

[RequireComponent(typeof(Collider))]
public class RoomTrigger : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Optional statue controller for the Route of Echoes.")]
    public StatueController statue;
    public MuseumRoomId roomId = MuseumRoomId.Conversations;

    private bool _hasTriggered = false;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        _hasTriggered = true;

        switch (roomId)
        {
            case MuseumRoomId.Reconstruction:
                MuseumGameManager.Instance?.SetObjective(MuseumHudMessages.Room2Objective);
                MuseumHud.EnsureExists()?.SetStatus(MuseumHudMessages.Room2CardsHint);
                break;

            case MuseumRoomId.Conversations:
                MuseumGameManager.Instance?.SetObjective(MuseumHudMessages.EchoesObjective);
                statue?.OnPlayerEnterRoom();
                break;

            case MuseumRoomId.Lights:
                if (MuseumGameManager.Instance != null &&
                    MuseumGameManager.Instance.CurrentObjective == MuseumHudMessages.Room4CompleteObjective)
                    return;

                MuseumGameManager.Instance?.SetObjective(MuseumHudMessages.Room4MuseumObjective);
                MuseumHud.EnsureExists()?.SetStatus(MuseumHudMessages.Room4MuseumEntryStatus);
                break;
        }
    }
}
