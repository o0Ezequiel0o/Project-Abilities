using System;
using UnityEngine;

public class PlayerProvider : MonoBehaviour, IPlayerProvider, IPlayerRegister
{
    public LocalPlayer LocalPlayer { get; private set; }
    public event Action<LocalPlayer> OnLocalPlayerSpawned;

    public void Register(LocalPlayer player)
    {
        LocalPlayer = player;
        OnLocalPlayerSpawned?.Invoke(player);
    }

    public void Unregister(LocalPlayer player)
    {
        if (LocalPlayer == player) LocalPlayer = null;
    }
}