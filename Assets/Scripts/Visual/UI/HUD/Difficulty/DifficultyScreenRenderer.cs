using UnityEngine;
using Zeke.UI;
using TMPro;
using VContainer;

public class DifficultyScreenRenderer : MonoBehaviour
{
    [SerializeField] private UIWindow window;

    private Run run;

    [Inject]
    public void Construct(Run run)
    {
        this.run = run;
    }

    private void Update()
    {
        window.TryGetElement<TextMeshProUGUI>("Difficulty").SetText(Mathf.FloorToInt(run.Difficulty).ToString());
    }
}