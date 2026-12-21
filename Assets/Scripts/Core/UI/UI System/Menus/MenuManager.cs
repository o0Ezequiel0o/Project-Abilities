using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zeke.UI.MenuManagment
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField] private Dictionary<MenuIdentifier, Dictionary<MenuState, List<MenuInteraction>>> interactions;
        [SerializeField] private Dictionary<MenuIdentifier, List<MenuConstraint>> constraints;

        private readonly Dictionary<MenuIdentifier, List<Menu>> registeredMenus = new Dictionary<MenuIdentifier, List<Menu>>();

        public void RegisterMenu(Menu menu)
        {
            if (menu.Identifier == null)
            {
                Debug.LogWarning("Can't register menu with null identifier", menu);
                return;
            }

            if (!registeredMenus.TryGetValue(menu.Identifier, out List<Menu> menus))
            {
                menus = new List<Menu>();
                registeredMenus.Add(menu.Identifier, menus);
            }

            if (menus.Contains(menu))
            {
                Debug.LogWarning("Duplicate key and menu pair", menu);
                return;
            }

            menus.Add(menu);

            menu.OnMenuOpened += OnMenuOpened;
            menu.OnMenuClosed += OnMenuClosed;
        }

        public void UnregisterMenu(Menu menu)
        {
            if (menu.Identifier == null || !registeredMenus.TryGetValue(menu.Identifier, out List<Menu> menus))
            {
                return;
            }

            menus.Remove(menu);

            menu.OnMenuOpened -= OnMenuOpened;
            menu.OnMenuClosed -= OnMenuClosed;
        }

        public bool CanOpen(Menu menu)
        {
            return TryPerformAction(menu, checkOpen: true);
        }

        public bool CanClose(Menu menu)
        {
            return TryPerformAction(menu, checkOpen: false);
        }

        private bool TryPerformAction(Menu menu, bool checkOpen)
        {
            if (constraints == null || menu.Identifier == null || !constraints.TryGetValue(menu.Identifier, out List<MenuConstraint> menuConstraints))
            {
                return true;
            }

            for (int i = 0; i < menuConstraints.Count; i++)
            {
                MenuConstraint constraint = menuConstraints[i];
                bool blocksAction = checkOpen ? constraint.avoidsOpening : constraint.avoidsClosing;

                if (!blocksAction) continue;

                if (constraint.menu != null && registeredMenus.TryGetValue(constraint.menu, out List<Menu> menuInstances))
                {
                    for (int x = 0; x < menuInstances.Count; x++)
                    {
                        if (StateEquals(constraint.state, menuInstances[x].Window))
                        {
#if UNITY_EDITOR
                            string action = checkOpen ? "open" : "close";
                            Debug.Log($"{menuInstances[x].name} ({menuInstances.Count - 1} duplicate keys) is not letting {menu} {action}.");
#endif
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private void OnMenuOpened(Menu menu) => ExecuteEvents(MenuState.Open, menu);
        private void OnMenuClosed(Menu menu) => ExecuteEvents(MenuState.Close, menu);

        private void ExecuteEvents(MenuState @event, Menu menu)
        {
            if (interactions == null || menu.Identifier == null) return;

            if (interactions.TryGetValue(menu.Identifier, out Dictionary<MenuState, List<MenuInteraction>> menuInteractions) &&
                menuInteractions != null &&
                menuInteractions.TryGetValue(@event, out List<MenuInteraction> interaction))
            {
                for (int i = 0; i < interaction.Count; i++)
                {
                    ExecuteEvent(interaction[i]);
                }
            }
        }

        private void ExecuteEvent(MenuInteraction menuInteraction)
        {
            switch (menuInteraction.@event)
            {
                case MenuState.Open:
                    SetMenusVisibility(menuInteraction.menu, true);
                    break;

                case MenuState.Close:
                    SetMenusVisibility(menuInteraction.menu, false);
                    break;
            }
        }

        private void SetMenusVisibility(MenuIdentifier identifier, bool visibility)
        {
            if (identifier == null || !registeredMenus.TryGetValue(identifier, out List<Menu> menus))
            {
                return;
            }

            for (int i = 0; i < menus.Count; i++)
            {
                menus[i].Window.SetGraphicVisibility(visibility);
            }
        }

        private bool StateEquals(MenuState state, UIWindow window)
        {
            return (state == MenuState.Open && window.IsVisible) || (state == MenuState.Close && !window.IsVisible);
        }

        [Serializable]
        private struct MenuInteraction
        {
            public MenuIdentifier menu;
            public MenuState @event;
        }

        [Serializable]
        private struct MenuConstraint
        {
            public MenuIdentifier menu;
            public MenuState state;

            public bool avoidsOpening;
            public bool avoidsClosing;
        }

        private enum MenuState
        {
            Open,
            Close
        }
    }
}