using System;
using System.Collections.Generic;
using UnityEngine;

public class Run : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private GameDifficulty difficulty;

    public float Difficulty { get; set; } = 0f;
    public float CostMultiplier { get; set; } = 1f;

    public event Action OnPause;
    public event Action OnResume;

    public bool IsPaused => pauseIDs.Count > 0;
    public float RunTimer { get; private set; }

    private float difficultyRamp = 0f;

    private int currentID = int.MinValue;

    private readonly List<GameSpeedModifier> timeScaleModifiers = new List<GameSpeedModifier>();
    private readonly HashSet<PauseID> pauseIDs = new HashSet<PauseID>();

    public class PauseID { }

    public class GameSpeedModifier
    {
        public float Modifier { get; private set; }

        public GameSpeedModifier(float modifier)
        {
            Modifier = modifier;
        }
    }

    public int GetUniqueID()
    {
        int uniqueID = currentID;
        currentID += 1;

        return uniqueID;
    }

    public void Pause(PauseID pauseID)
    {
        if (pauseID == null) return;
        if (pauseIDs.Contains(pauseID)) return;

        pauseIDs.Add(pauseID);
        UpdateTimeScale();

        if (pauseIDs.Count == 1)
        {
            OnPause?.Invoke();
        }
    }

    public void Unpause(PauseID pauseID)
    {
        if (pauseID == null) return;
        if (!pauseIDs.Contains(pauseID)) return;

        pauseIDs.Remove(pauseID);
        UpdateTimeScale();

        if (pauseIDs.Count == 0)
        {
            OnResume?.Invoke();
        }
    }

    public void AddTimeScaleModifier(GameSpeedModifier modifier)
    {
        timeScaleModifiers.Add(modifier);
        UpdateTimeScale();
    }

    public void RemoveTimeScaleModifier(GameSpeedModifier modifier)
    {
        timeScaleModifiers.Remove(modifier);
        UpdateTimeScale();
    }

    private void ClearTimeScaleModifiers()
    {
        timeScaleModifiers.Clear();
        UpdateTimeScale();
    }

    private void ClearPauseIDs()
    {
        pauseIDs.Clear();
        UpdateTimeScale();
    }

    private void UpdateTimeScale()
    {
        float timeScale = 1f;

        if (pauseIDs.Count <= 0)
        {
            for (int i = 0; i < timeScaleModifiers.Count; i++)
            {
                timeScale *= timeScaleModifiers[i].Modifier;
            }
        }
        else
        {
            timeScale = 0f;
        }

        Time.timeScale = timeScale;
    }

    private void Awake()
    {
        ResetValuesToDefault();

        ClearPauseIDs();
        ClearTimeScaleModifiers();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        RunTimer += Time.deltaTime;
        UpdateDifficulty();
    }

    private void UpdateDifficulty()
    {
        difficultyRamp += difficulty.DifficultyRampUp * Time.deltaTime;
        Difficulty += (difficulty.DifficultyScaleRate + difficultyRamp) * Time.deltaTime;

        CostMultiplier += difficulty.PriceScalePerSecond * Time.deltaTime;
    }

    private void ResetValuesToDefault()
    {
        Difficulty = difficulty.StartingDifficulty;
        difficultyRamp = 0f;
        CostMultiplier = 1;
        RunTimer = 0f;
    }
}