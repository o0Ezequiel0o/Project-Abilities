using UnityEngine;
using Zeke.UI;

[RequireComponent(typeof(UIWindow))]
public class PauseWindow : MonoBehaviour
{
    [SerializeField] private UIWindow uiWindow;

    private readonly Run.PauseID pauseID = new Run.PauseID();

    private void Reset()
    {
        uiWindow = GetComponent<UIWindow>();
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
        if (Run.IsNull) return;
        Run.Instance.Pause(pauseID);
    }

    private void OnWindowClosed(UIWindow _)
    {
        if (Run.IsNull) return;
        Run.Instance.Unpause(pauseID);
    }
}