using UnityEngine;
using VContainer;
using Zeke.UI;

namespace Zeke.Items.UI
{
    public class ItemsScreenLoader : MonoBehaviour, IUIToggeable
    {
        [SerializeField] private ItemsHUDInterface window;
        [SerializeField] private ItemsMenuInterface menuWindow;

        private ItemHandler itemHandler;

        private Run run;

        [Inject]
        public void Construct(Run run)
        {
            this.run = run;
            run.OnPlayerAdded += OnPlayerAdded;
        }

        private void OnPlayerAdded(Player newPlayer)
        {
            run.OnPlayerAdded -= OnPlayerAdded;

            bool playerHasRequiredComponents = newPlayer.TryGetComponent(out itemHandler);

            if (!playerHasRequiredComponents) return;

            window.AddMissingItems(itemHandler);
            SubscribeToEvents();
        }

        public void SetGraphicVisibility(bool state) => menuWindow.Window.SetGraphicVisibility(state);
        public void ToggleGraphicVisibility() => menuWindow.Window.ToggleGraphicVisibility();

        private void SubscribeToEvents()
        {
            itemHandler.OnItemAdded += OnItemAdded;
            itemHandler.OnItemRemoved += OnItemRemoved;
            itemHandler.OnStacksAdded += UpdateItemStacks;
            itemHandler.OnStacksRemoved += UpdateItemStacks;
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