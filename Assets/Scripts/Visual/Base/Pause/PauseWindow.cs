using UnityEngine;
using VContainer;
using Zeke.UI;

[RequireComponent(typeof(UIWindow))]
public class PauseWindow : MonoBehaviour
{
    [SerializeField] private UIWindow uiWindow;

    private GameTimeHandler gameTimeHandler;

    [Inject]
    public void Construct(GameTimeHandler gameTimeHandler)
    {
        this.gameTimeHandler = gameTimeHandler;
    }

    private void Reset()
    {
        uiWindow = GetComponent<UIWindow>();
    }

    private void Start()
    {
        if (!gameTimeHandler.IsPaused && uiWindow.IsVisible)
        {
            gameTimeHandler.RequestPause(this);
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
        if (gameTimeHandler == null) return;
        gameTimeHandler.RequestPause(this);
    }

    private void OnWindowClosed(UIWindow _)
    {
        if (gameTimeHandler == null) return;
        gameTimeHandler.ReleasePause(this);
    }
}