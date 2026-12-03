using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.UI.MenuManagment
{
    public class MenuManager : GameService<MenuManager>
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
                registeredMenus.Add(menu.Identifier, new List<Menu>());
            }

            if (registeredMenus[menu.Identifier].Contains(menu))
            {
                Debug.LogWarning("Duplicate key and menu pair");
                return;
            }

            registeredMenus[menu.Identifier].Add(menu);

            menu.OnMenuOpened += OnMenuOpened;
            menu.OnMenuClosed += OnMenuClosed;
        }

        public void UnregisterMenu(Menu menu)
        {
            if (!registeredMenus.TryGetValue(menu.Identifier, out List<Menu> menus))
            {
                return;
            }

            registeredMenus[menu.Identifier].Remove(menu);

            menu.OnMenuOpened -= OnMenuOpened;
            menu.OnMenuClosed -= OnMenuClosed;
        }

        public bool CanOpen(Menu menu)
        {
            return TryPerformAction(menu, constraints => constraints.avoidsOpening);
        }

        public bool CanClose(Menu menu)
        {
            return TryPerformAction(menu, constraints => constraints.avoidsClosing);
        }

        private bool TryPerformAction(Menu menu, Func<MenuConstraint, bool> constraints)
        {
            if (!this.constraints.TryGetValue(menu.Identifier, out List<MenuConstraint> menuConstraints))
            {
                return true;
            }

            for (int i = 0; i < menuConstraints.Count; i++)
            {
                if (registeredMenus.TryGetValue(menuConstraints[i].menu, out List<Menu> menuInstances))
                {
                    for (int x = 0; x < menuInstances.Count; x++)
                    {
                        if (StateEquals(menuConstraints[i].state, menuInstances[x].Window) && constraints(menuConstraints[i]))
                        {
                            Debug.Log($"{menuInstances[x].name} ({menuInstances.Count} duplicate keys) is not letting {menu} open.");
                            return false;
                        }

                    }
                }
            }

            return true;
        }

        protected override void InitializeService()
        {
            registeredMenus.Clear();
        }

        private void OnMenuOpened(Menu menu) => ExecuteEvents(MenuState.Open, menu);
        private void OnMenuClosed(Menu menu) => ExecuteEvents(MenuState.Close, menu);

        private void ExecuteEvents(MenuState @event, Menu menu)
        {
            if (interactions.TryGetValue(menu.Identifier, out Dictionary<MenuState, List<MenuInteraction>> menuInteractions))
            {
                if (menuInteractions.TryGetValue(@event, out List<MenuInteraction> interaction))
                {
                    for (int i = 0; i < interaction.Count; i++)
                    {
                        ExecuteEvent(interaction[i]);
                    }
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
            List<Menu> menus = registeredMenus[identifier];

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