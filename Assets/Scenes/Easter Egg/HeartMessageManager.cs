using System;
using UnityEngine;

public class HeartMessageManager : MonoBehaviour
{
    public event Action OnHeartSpawned;
    public int Counter { get; private set; } = 0;

    public void RegisterHeart(GameObject heart)
    {
        if (heart != null) IncreaseCounter();
    }

    private void IncreaseCounter()
    {
        Counter += 1;
        OnHeartSpawned?.Invoke();
    }
}