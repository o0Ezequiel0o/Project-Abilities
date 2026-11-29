using UnityEngine;
using System;

public class DestroyEventTracker : MonoBehaviour
{
    public event Action<GameObject> OnDestroyed;

    private void OnDestroy()
    {
        OnDestroyed?.Invoke(gameObject);
    }
}