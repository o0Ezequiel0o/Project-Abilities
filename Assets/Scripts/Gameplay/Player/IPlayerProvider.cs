using System;

public interface IPlayerProvider
{
    public LocalPlayer LocalPlayer { get; }
    public event Action<LocalPlayer> OnLocalPlayerSpawned;
}