using UnityEngine;
using Zeke.UI;
using TMPro;
using VContainer;

public class DifficultyScreenRenderer : MonoBehaviour
{
    [SerializeField] private UIWindow window;

    private RunDifficultyHandler runDifficultyHandler;

    [Inject]
    public void Construct(RunDifficultyHandler runDifficultyHandler)
    {
        this.runDifficultyHandler = runDifficultyHandler;
    }

    private void Update()
    {
        window.TryGetElement<TextMeshProUGUI>("Difficulty").SetText(Mathf.FloorToInt(runDifficultyHandler.Difficulty).ToString());
    }
}