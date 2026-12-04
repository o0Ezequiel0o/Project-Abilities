using UnityEngine;
using VContainer;
using Zeke.UI;

namespace Zeke.Items.UI
{
    public class ItemsScreenLoader : MonoBehaviour, IUIToggeable
    {
        [SerializeField] private ItemsHUDInterface window;
        [SerializeField] private ItemsMenuInterface menuWindow;

        private IPlayerProvider playerProvider;

        [Inject]
        public void Construct(IPlayerProvider playerProvider)
        {
            this.playerProvider = playerProvider;
        }

        private void Start()
        {
            playerProvider.OnLocalPlayerSpawned += UpdateInterface;

            if (playerProvider.LocalPlayer != null)
            {
                UpdateInterface(playerProvider.LocalPlayer);
            }
        }

        private void UpdateInterface(LocalPlayer newPlayer)
        {
            ItemHandler handler = newPlayer.GetComponent<ItemHandler>();

            window.AddMissingItems(handler);
            SubscribeToEvents(handler);
        }

        public void SetGraphicVisibility(bool state) => menuWindow.Window.SetGraphicVisibility(state);
        public void ToggleGraphicVisibility() => menuWindow.Window.ToggleGraphicVisibility();

        private void SubscribeToEvents(ItemHandler handler)
        {
            handler.OnItemAdded += OnItemAdded;
            handler.OnItemRemoved += OnItemRemoved;
            handler.OnStacksAdded += UpdateItemStacks;
            handler.OnStacksRemoved += UpdateItemStacks;
        }

        private void OnItemAdded(ItemData itemData)
        {
            window.AddItem(itemData, 1);
            menuWindow.AddItem(itemData, 1);
        }

        private void OnItemRemoved(ItemData itemData)
        {
            window.RemoveItem(itemData);
            menuWindow.RemoveItem(itemData);
        }

        private void UpdateItemStacks(ItemHandler.ItemStackUpdate @event)
        {
            window.UpdateItemStacks(@event);
            menuWindow.UpdateItemStacks(@event);
        }
    }
}