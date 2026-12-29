using System;
using UnityEngine;

public class PlayerProvider : MonoBehaviour, IPlayerProvider, IPlayerRegister
{
    public LocalPlayer LocalPlayer { get; private set; }
    public event Action<LocalPlayer> OnLocalPlayerSpawned;

    public void Register(LocalPlayer player)
    {
        if (LocalPlayer != null)
        {
            throw new Exception($"There can only be one {nameof(LocalPlayer)} at a time. Cannot register '{player.name}' (current: {LocalPlayer.name}).");
        }

        LocalPlayer = player;
        OnLocalPlayerSpawned?.Invoke(player);
    }

    public void Unregister(LocalPlayer player)
    {
        if (LocalPlayer == player) LocalPlayer = null;
    }
}