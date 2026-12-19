using UnityEngine;

public class RunDifficultyHandler : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private GameDifficulty difficulty;

    public float Difficulty { get; private set; } = 0f;
    public float PriceMultiplier { get; private set; } = 1f;

    private float difficultyRamp = 0f;

    public void ApplyStageDifficultyJump()
    {
        Difficulty += difficulty.DifficultyPerLevel;
    }

    private void Awake()
    {
        ResetValuesToDefault();
    }

    private void Update()
    {
        UpdateDifficulty();
    }

    private void UpdateDifficulty()
    {
        difficultyRamp += difficulty.DifficultyRampUp * Time.deltaTime;
        Difficulty += (difficulty.DifficultyScaleRate + difficultyRamp) * Time.deltaTime;

        PriceMultiplier += difficulty.PriceScalePerSecond * Time.deltaTime;
    }

    private void ResetValuesToDefault()
    {
        Difficulty = difficulty.StartingDifficulty;
        difficultyRamp = 0f;
        PriceMultiplier = 1;
    }
}