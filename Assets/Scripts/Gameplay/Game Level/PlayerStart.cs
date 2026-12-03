using UnityEngine;
using VContainer;

public class PlayerStart : MonoBehaviour
{
    private Run run;

    private bool subscribed = false;

    [Inject]
    public void Construct(Run run)
    {
        this.run = run;
        TrySubscribe();
    }

    private void Start()
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsInactive.Include);

        for (int i = 0; i < players.Length; i++)
        {
            MovePlayerToPoint(players[i]);
        }
    }

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        if (run == null || !subscribed) return;
        run.OnPlayerSpawned -= MovePlayerToPoint;
    }

    private void MovePlayerToPoint(Player player)
    {
        player.transform.position = transform.position;
    }

    private void TrySubscribe()
    {
        if (!subscribed && isActiveAndEnabled && run != null)
        {
            run.OnPlayerSpawned += MovePlayerToPoint;
            subscribed = true;
        }
    }
}