using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zeke.EventSystem;
using Zeke.UI;
using Zeke.InteractionSystem;
using VContainer;
using VContainer.Unity;
using UnityEngine.Localization;
using Zeke.Items.Animations;

namespace Zeke.Items
{
    public abstract class ItemGenerator : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
    {
        [SerializeField] protected ItemSettings itemSettings;
        [SerializeField] protected ItemGeneratorDrops drops;

        [Header("Animation")]
        [SerializeField] private ItemSlotAnimator slotAnimator = new ItemSlotAnimator();

        [field: Header("Visual - Object")]
        [field: SerializeField] public Sprite InteractOverlay { get; private set; }

        [field: Header("Visual - UI")]
        [SerializeField] private UIWindow itemSelectionWindow;
        [SerializeField] private UIWindow itemOptionWindow;

        [field: Header("Visual - Tooltip UI")]
        [SerializeField] private LocalizedString objectName;
        [field: SerializeField] public Sprite Icon { get; private set; }

        [Header("Settings")]
        [SerializeField] protected int baseCost;

        [Header("Selection")]
        [SerializeField] protected int options = 3;

        public ItemSlotAnimator SlotAnimator => slotAnimator;

        public string Name => objectName.GetLocalizedString();
        public string Cost => $"{cost} gold";

        protected int cost = 0;

        private UIWindow windowInstance;

        private readonly List<UIWindow> spawnedOptionWindows = new List<UIWindow>();

        private IObjectResolver resolver;

        private GameTimeHandler gameTimeHandler;
        private RunEventBus runEventBus;
        private IRunScreenCanvas screenCanvas;
        private RunItemRegistry itemRegistry;
        private RunDifficultyHandler runDifficultyHandler;

        private bool selectionEnabled = false;

        [Inject]
        public void Construct(IObjectResolver resolver, IRunScreenCanvas screenCanvas, RunEventBus runEventBus, RunItemRegistry itemRegistry, GameTimeHandler gameTimeHandler, RunDifficultyHandler runDifficultyHandler)
        {
            this.resolver = resolver;
            this.screenCanvas = screenCanvas;

            this.runEventBus = runEventBus;
            this.itemRegistry = itemRegistry;
            this.gameTimeHandler = gameTimeHandler;
            this.runDifficultyHandler = runDifficultyHandler;
        }

        public abstract bool CanSelect(GameObject source);

        public abstract bool CanInteract(GameObject source);

        public abstract bool CanHack(GameObject source);

        public abstract bool Interact(GameObject source);

        public abstract bool Hack(GameObject source);

        public List<ItemData> GetRandomItems(int amount)
        {
            return RollItems(amount);
        }

        public ItemData GetRandomItem()
        {
            return RollItem();
        }

        protected virtual void Start()
        {
            int newValue = Mathf.FloorToInt(baseCost * runDifficultyHandler.PriceMultiplier);

            if (baseCost >= 1 && newValue <= 0)
            {
                newValue = 0;
            }

            cost = newValue;
        }

        protected virtual void OnDestroy()
        {
            slotAnimator?.StopTweens();
        }

        protected void GenerateOptions(GameObject source, int amount)
        {
            List<ItemData> generatedItems = RollItems(amount);

            runEventBus.Invoke(new OnOptionGeneratedEvent(this, generatedItems));

            CreateOptionsUIWindow(generatedItems, source);
        }

        protected void DisableColliders()
        {
            Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }

        protected void DestroyObject()
        {
            Destroy(gameObject);
        }

        private List<ItemData> RollItems(int amount)
        {
            List<ItemData> generatedItems = new List<ItemData>(amount);

            for (int i = 0; i < amount; i++)
            {
                generatedItems.Add(RollItem());
            }

            return generatedItems;
        }

        private ItemData RollItem()
        {
            ItemRarity rarity = WeightedSelect.SelectElement(drops.RaritySlots).rarity;
            return itemRegistry.GetRandomItem(rarity, drops.Blacklist);
        }

        private void CreateOptionsUIWindow(List<ItemData> generatedItems, GameObject source)
        {
            windowInstance = resolver.Instantiate(itemSelectionWindow, screenCanvas.Root);
            LayoutGroup layoutGroupRoot = windowInstance.TryGetElement<LayoutGroup>("Layout Group");

            slotAnimator?.StopTweens();
            float cumulativeDelay = 0f;

            for (int i = 0; i < generatedItems.Count; i++)
            {
                ItemData item = generatedItems[i];
                UIWindow window = CreateItemOptionUIWindow(layoutGroupRoot.transform, item, source);

                ItemRevealProfile profile = slotAnimator.GetRevealProfile(item.Rarity);
                bool lastOption = i == generatedItems.Count - 1;

                slotAnimator.PlayReveal(window, item.Rarity, profile, itemSettings, cumulativeDelay, 
                    lastOption
                        ? () => { selectionEnabled = true; SetHoverInteractable(true); } 
                        : null);

                spawnedOptionWindows.Add(window);
                cumulativeDelay += slotAnimator.OptionAppearDuration + (profile.AnticipationDuration * 0.5f);
            }

            gameTimeHandler.RequestPause(this);
        }

        private UIWindow CreateItemOptionUIWindow(Transform root, ItemData generatedItem, GameObject source)
        {
            UIWindow optionWindowInstance = resolver.Instantiate(itemOptionWindow, root);

            optionWindowInstance.TryGetElement<Image>("Image").sprite = generatedItem.Icon;
            optionWindowInstance.TryGetElement<TextMeshProUGUI>("Name").text = generatedItem.Name;
            optionWindowInstance.TryGetElement<TextMeshProUGUI>("Description").text = generatedItem.Description;

            Button button = optionWindowInstance.TryGetElement<Button>("Button");
            button.onClick.AddListener(() => OnOptionSelected(source, generatedItem, optionWindowInstance));

            return optionWindowInstance;
        }

        private void SetHoverInteractable(bool enabled)
        {
            for (int i = 0; i < spawnedOptionWindows.Count; i++)
            {
                UIWindow window = spawnedOptionWindows[i];
                window.TryGetElement<HoverElement>("Hover").SetInteractable(enabled);
            }
        }

        private void OnOptionSelected(GameObject source, ItemData generatedItem, UIWindow selectedWindow)
        {
            if (!selectionEnabled) return;

            selectionEnabled = false;
            SetHoverInteractable(false);

            if (source.TryGetComponent(out ItemHandler itemHandler))
            {
                itemHandler.AddItem(generatedItem);
            }

            for (int i = 0; i < spawnedOptionWindows.Count; i++)
            {
                UIWindow window = spawnedOptionWindows[i];

                if (window == null) continue;

                GameObject windowGraphic = window.GraphicRoot;

                if (window == selectedWindow)
                {
                    runEventBus.Invoke(new OnItemSelectedEvent(this, generatedItem));

                    slotAnimator.PlaySelect(window.gameObject, () =>
                    {
                        slotAnimator.PlayDisappear(window.gameObject);
                        slotAnimator.PlayMenuPopOut(windowInstance.GraphicRoot, CloseOptionsWindow);
                    });
                }
                else
                {
                    slotAnimator.PlayDisappear(windowGraphic);
                }
            }
        }

        private void CloseOptionsWindow()
        {
            slotAnimator?.StopTweens();

            if (windowInstance != null)
            {
                windowInstance.DestroyWindow();
                spawnedOptionWindows.Clear();
            }

            gameTimeHandler.ReleasePause(this);
        }

        public readonly struct OnOptionGeneratedEvent : IEvent
        {
            public readonly ItemGenerator itemGenerator;
            public readonly List<ItemData> generatedItems;

            public OnOptionGeneratedEvent(ItemGenerator itemGenerator, List<ItemData> generatedItems)
            {
                this.itemGenerator = itemGenerator;
                this.generatedItems = generatedItems;
            }
        }

        public readonly struct OnItemSelectedEvent : IEvent
        {
            public readonly ItemGenerator itemGenerator;
            public readonly ItemData itemData;

            public OnItemSelectedEvent(ItemGenerator itemGenerator, ItemData itemData)
            {
                this.itemGenerator = itemGenerator;
                this.itemData = itemData;
            }
        }
    }
}