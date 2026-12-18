using System;
using System.Collections.Generic;
using UnityEngine;

public class GameTimeHandler : MonoBehaviour
{
    public event Action OnPause;
    public event Action OnResume;

    public bool IsPaused => pauseRequesters.Count > 0;

    private readonly List<GameTimeModifier> timeModifiers = new List<GameTimeModifier>();
    private readonly HashSet<object> pauseRequesters = new HashSet<object>();

    public class GameTimeModifier
    {
        public float Multiplier { get; private set; }

        public GameTimeModifier(float multiplier)
        {
            Multiplier = multiplier;
        }
    }

    public void RequestPause(object requester)
    {
        if (requester == null) return;
        if (!pauseRequesters.Add(requester)) return;

        UpdateTimeScale();

        if (pauseRequesters.Count == 1)
        {
            OnPause?.Invoke();
        }
    }

    public void ReleasePause(object requester)
    {
        if (requester == null) return;
        if (!pauseRequesters.Remove(requester)) return;

        UpdateTimeScale();

        if (pauseRequesters.Count == 0)
        {
            OnResume?.Invoke();
        }
    }

    public void AddTimeModifier(GameTimeModifier modifier)
    {
        if (modifier != null && !timeModifiers.Contains(modifier))
        {
            timeModifiers.Add(modifier);
            UpdateTimeScale();
        }
    }

    public void RemoveTimeModifier(GameTimeModifier modifier)
    {
        if (timeModifiers.Remove(modifier))
        {
            UpdateTimeScale();
        }
    }

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        ClearPauseRequesters();
        ClearTimeModifiers();
    }

    private void ClearTimeModifiers()
    {
        timeModifiers.Clear();
        UpdateTimeScale();
    }

    private void ClearPauseRequesters()
    {
        pauseRequesters.Clear();
        UpdateTimeScale();
    }

    private void UpdateTimeScale()
    {
        float timeScale = 1f;

        if (pauseRequesters.Count <= 0)
        {
            for (int i = 0; i < timeModifiers.Count; i++)
            {
                timeScale *= timeModifiers[i].Multiplier;
            }
        }
        else
        {
            timeScale = 0f;
        }

        Time.timeScale = timeScale;
    }
}