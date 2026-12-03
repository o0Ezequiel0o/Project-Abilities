using UnityEngine;
using VContainer;
using Zeke.UI;

[RequireComponent(typeof(UIWindow))]
public class PauseWindow : MonoBehaviour
{
    [SerializeField] private UIWindow uiWindow;

    private readonly Run.PauseID pauseID = new Run.PauseID();

    private Run run;

    [Inject]
    public void Construct(Run run)
    {
        this.run = run;
    }

    private void Reset()
    {
        uiWindow = GetComponent<UIWindow>();
    }

    private void Start()
    {
        if (!run.IsPaused && uiWindow.IsVisible)
        {
            run.Pause(pauseID);
        }
    }

    private void OnEnable()
    {
        uiWindow.OnWindowOpened += OnWindowOpened;
        uiWindow.OnWindowClosed += OnWindowClosed;
    }

    private void OnDisable()
    {
        uiWindow.OnWindowOpened -= OnWindowOpened;
        uiWindow.OnWindowClosed -= OnWindowClosed;
    }

    private void OnWindowOpened(UIWindow _)
    {
        if (run == null) return;
        run.Pause(pauseID);
    }

    private void OnWindowClosed(UIWindow _)
    {
        if (run == null) return;
        run.Unpause(pauseID);
    }
}