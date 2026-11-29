using UnityEngine;
using System;

public class GraphicVisibilityTracker : MonoBehaviour
{
    public event Action OnEnabled;
    public event Action OnDisabled;

    private void OnEnable()
    {
        OnEnabled?.Invoke();
    }

    private void OnDisable()
    {
        OnDisabled?.Invoke();
    }
}