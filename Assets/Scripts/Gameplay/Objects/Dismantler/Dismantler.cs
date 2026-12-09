using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;
using Zeke.InteractionSystem;
using Zeke.UI;

namespace Zeke.Items
{
    public class Dismantler : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
    {
        [field: Header("Settings")]
        [SerializeField] private ItemSettings itemSettings;
        [SerializeField] private DismantlerRewards rewards;
        [SerializeField] private ItemBlacklist disallowedItems;

        [field: Header("Visual - Object")]
        [field: SerializeField] public Sprite InteractOverlay { get; private set; }

        [field: Header("Visual - UI")]
        [SerializeField] private UIWindow itemSelectionWindow;
        [SerializeField] private UIWindow ItemSlotWindow;

        [Space]

        [SerializeField] private Color selectedSlotColor;
        [SerializeField] private Color unselectedSlotColor;

        [field: Header("Visual - Tooltip UI")]
        [SerializeField] private LocalizedString objectName;
        [field: SerializeField] public Sprite Icon { get; private set; }

        public string Name => objectName.GetLocalizedString();

        public string Cost => $"No Cost";

        private UIWindow windowInstance;
        private SlotData selectedSlot;

        private IObjectResolver resolver;

        private Run run;
        private IRunScreenCanvas screenCanvas;

        private readonly Run.PauseID pauseID = new Run.PauseID();

        private class SlotData
        {
            public readonly UIWindow window;
            public readonly Item item;

            public SlotData(UIWindow window, Item item)
            {
                this.window = window;
                this.item = item;
            }
        }

        [Inject]
        public void Construct(IObjectResolver resolver, Run run, IRunScreenCanvas screenCanvas)
        {
            this.resolver = resolver;

            this.run = run;
            this.screenCanvas = screenCanvas;
        }

        public bool CanSelect(GameObject source)
        {
            return true;
        }

        public bool CanInteract(GameObject source)
        {
            return true;
        }

        public bool Interact(GameObject source)
        {
            CreateMenu(source);

            return true;
        }

        private void CreateMenu(GameObject source)
        {
            run.Pause(pauseID);

            windowInstance = resolver.Instantiate(itemSelectionWindow, screenCanvas.Root);
            windowInstance.TryGetElement<Button>("Close Button").onClick.AddListener(OnCloseMenu);

            RectTransform root = windowInstance.TryGetElement<GridLayoutGroup>("Layout Group").GetComponent<RectTransform>();

            if (source.TryGetComponent(out ItemHandler itemHandler))
            {
                GenerateMenuSlots(itemHandler, root);
            }

            windowInstance.TryGetElement<Button>("Dismantle Button").onClick.AddListener(() => OnDismantle(source));
            windowInstance.TryGetElement<Button>("Dismantle All Button").onClick.AddListener(() => OnDismantleAll(source));
        }

        private void GenerateMenuSlots(ItemHandler itemHandler, RectTransform root)
        {
            List<Item> items = itemHandler.Items;

            for (int i = 0; i < items.Count; i++)
            {
                Item item = items[i];

                if (disallowedItems.IsBlacklisted(item.Data)) continue;

                UIWindow slot = resolver.Instantiate(ItemSlotWindow, root);

                slot.TryGetElement<Image>("Icon").sprite = item.Data.Icon;
                slot.TryGetElement<TextMeshProUGUI>("Stacks").SetText("x" + item.stacks.ToString());

                Image iconOutline = slot.TryGetElement<Image>("Icon Outline");

                iconOutline.sprite = item.Data.Outline;
                iconOutline.color = itemSettings.GetRarityColor(item.Data.Rarity);

                slot.TryGetElement<Button>("Clickbox").onClick.AddListener(() => OnSlotSelected(new SlotData(slot, item)));
                slot.TryGetElement<Image>("Select Overlay").color = unselectedSlotColor;
            }
        }

        private void OnSlotSelected(SlotData slotData)
        {
            if (selectedSlot != null)
            {
                selectedSlot.window.TryGetElement<Image>("Select Overlay").color = unselectedSlotColor;
            }

            slotData.window.TryGetElement<Image>("Select Overlay").color = selectedSlotColor;
            selectedSlot = slotData;
        }

        private void OnDismantle(GameObject source)
        {
            OnDismantle(source, 1);
        }

        private void OnDismantle(GameObject source, int stacks)
        {
            if (selectedSlot == null) return;

            if (source.TryGetComponent(out ItemHandler itemHandler))
            {
                rewards.GiveRewards(selectedSlot.item.Data, itemHandler, stacks);
                itemHandler.RemoveItem(selectedSlot.item.Data, stacks);
                UpdateSelectedSlot();
            }

            //check if there's any new item mb?
        }

        private void OnDismantleAll(GameObject source)
        {
            if (selectedSlot == null) return;

            OnDismantle(source, selectedSlot.item.stacks);
        }

        private void UpdateSelectedSlot()
        {
            if (selectedSlot.item.stacks == 0)
            {
                selectedSlot.window.DestroyWindow();
                selectedSlot = null;
            }
            else
            {
                selectedSlot.window.TryGetElement<TextMeshProUGUI>("Stacks").SetText("x" + selectedSlot.item.stacks.ToString());
            }
        }

        private void OnCloseMenu()
        {
            selectedSlot = null;

            //cache this somehow and then update it for optimization
            Destroy(windowInstance.gameObject);
            run.Unpause(pauseID);
        }
    }
}