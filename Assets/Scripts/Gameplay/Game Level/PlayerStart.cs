using UnityEngine;
using VContainer;

public class PlayerStart : MonoBehaviour
{
    private IPlayerProvider playerProvider;

    [Inject]
    public void Construct(IPlayerProvider playerProvider)
    {
        this.playerProvider = playerProvider;
    }

    private void Start()
    {
        playerProvider.OnLocalPlayerSpawned += MovePlayerToPoint;

        if (playerProvider.LocalPlayer != null)
        {
            MovePlayerToPoint(playerProvider.LocalPlayer);
        }
    }

    private void OnEnable()
    {
        if (didStart)
        {
            playerProvider.OnLocalPlayerSpawned += MovePlayerToPoint;
        }
    }

    private void OnDisable()
    {
        if (playerProvider != null)
        {
            playerProvider.OnLocalPlayerSpawned -= MovePlayerToPoint;
        }
    }

    private void MovePlayerToPoint(LocalPlayer player)
    {
        player.transform.position = transform.position;
    }
}