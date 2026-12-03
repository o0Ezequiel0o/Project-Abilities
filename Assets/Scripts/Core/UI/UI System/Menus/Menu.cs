using UnityEngine;
using System;
using VContainer;

namespace Zeke.UI.MenuManagment
{
    [RequireComponent(typeof(UIWindow))]
    public class Menu : MonoBehaviour
    {
        [field: SerializeField] public MenuIdentifier Identifier { get; private set; }
        [field: SerializeField] public UIWindow Window { get; private set; }

        public event Action<Menu> OnMenuOpened;
        public event Action<Menu> OnMenuClosed;

        private MenuManager menuManager;

        private bool registered = false;
        private bool initialized = false;

        private void Reset()
        {
            Window = GetComponent<UIWindow>();
        }

        private void Awake()
        {
            Window.OnWindowOpened += OnWindowOpened;
            Window.OnWindowClosed += OnWindowClosed;

            Window.canOpen += CanOpen;
            Window.canClose += CanClose;
        }

        [Inject]
        public void Construct(MenuManager menuManager)
        {
            this.menuManager = menuManager;
        }

        private void Start()
        {
            if (!registered)
            {
                menuManager.RegisterMenu(this);
                initialized = true;
                registered = true;
            }
        }

        private void OnEnable()
        {
            if (!registered && initialized)
            {
                menuManager.RegisterMenu(this);
                registered = true;
            }
        }

        private void OnDisable()
        {
            if (menuManager != null && registered && initialized) return;
            {
                menuManager.UnregisterMenu(this);
                registered = false;
            }
        }

        private void OnWindowOpened(UIWindow window) => OnMenuOpened.Invoke(this);
        private void OnWindowClosed(UIWindow window) => OnMenuClosed.Invoke(this);

        private bool CanOpen() => menuManager.CanOpen(this);
        private bool CanClose() => menuManager.CanClose(this);
    }
}