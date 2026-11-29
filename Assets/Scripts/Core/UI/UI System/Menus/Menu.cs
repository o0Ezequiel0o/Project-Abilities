using UnityEngine;
using System;

namespace Zeke.UI.MenuManagment
{
    [RequireComponent(typeof(UIWindow))]
    public class Menu : MonoBehaviour
    {
        [field: SerializeField] public MenuIdentifier Identifier { get; private set; }
        [field: SerializeField] public UIWindow Window { get; private set; }

        public event Action<Menu> OnMenuOpened;
        public event Action<Menu> OnMenuClosed;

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

        private void OnEnable()
        {
            MenuManager.Instance.RegisterMenu(this);
        }

        private void OnDisable()
        {
            if (MenuManager.IsNull) return;
            MenuManager.Instance.UnregisterMenu(this);
        }

        private void OnWindowOpened(UIWindow window) => OnMenuOpened.Invoke(this);
        private void OnWindowClosed(UIWindow window) => OnMenuClosed.Invoke(this);

        private bool CanOpen() => MenuManager.Instance.CanOpen(this);
        private bool CanClose() => MenuManager.Instance.CanClose(this);
    }
}