using UnityEngine;
using VContainer;
using Zeke.PoolableGameObjects;
using Zeke.UpgradeSystem;

public class ScaleLevelWithDifficulty : MonoBehaviour, IPoolableGameObjectListener
{
    [Header("Dependency")]
    [SerializeField] private LevelHandler levelHandler;
    [SerializeField] private ScaleLevelWithDifficultySettings settings;

    private RunDifficultyHandler runDifficultyHandler;

    [Inject]
    public void Construct(RunDifficultyHandler runDifficultyHandler)
    {
        this.runDifficultyHandler = runDifficultyHandler;
    }

    public void OnRetrievedFromPool()
    {
        ScaleLevel();
    }

    public void OnSentToPool() { }

    private void Reset()
    {
        levelHandler = GetComponentInChildren<LevelHandler>();
    }

    private void Start()
    {
        ScaleLevel();
    }

    private void ScaleLevel()
    {
        int levels = Mathf.FloorToInt(settings.LevelPerDifficulty * runDifficultyHandler.Difficulty);
        levelHandler.IncreaseLevel(levels);
    }
}