using UnityEngine;
using VContainer;
using Zeke.PoolableGameObjects;
using Zeke.UpgradeSystem;

public class ScaleLevelWithDifficulty : MonoBehaviour, IPoolableGameObjectListener
{
    [Header("Dependency")]
    [SerializeField] private LevelHandler levelHandler;
    [SerializeField] private ScaleLevelWithDifficultySettings settings;

    private Run run;

    [Inject]
    public void Construct(Run run)
    {
        this.run = run;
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
        int levels = Mathf.FloorToInt(settings.LevelPerDifficulty * run.Difficulty);
        levelHandler.IncreaseLevel(levels);
    }
}