using System;
using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zeke.EventSystem;
using Zeke.UI;
using Zeke.InteractionSystem;
using VContainer;
using VContainer.Unity;
using UnityEngine.Localization;

namespace Zeke.Items
{
    public abstract class ItemGenerator : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
    {
        [SerializeField] protected ItemSettings itemSettings;
        [SerializeField] protected ItemGeneratorDrops drops;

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

        [Header("Animation")]
        [SerializeField] private float optionAppearDuration = 0.2f;

        public string Name => objectName.GetLocalizedString();

        public string Cost => $"{cost} gold";

        protected int cost = 0;

        private UIWindow windowInstance;

        private readonly List<UIWindow> spawnedOptionWindows = new List<UIWindow>();
        private readonly List<Sequence> activeRevealSequences = new List<Sequence>();
        private readonly List<Tween> activeIdleTweens = new List<Tween>();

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

            activeRevealSequences.Clear();
            activeIdleTweens.Clear();
            float cumulativeDelay = 0f;

            for (int i = 0; i < generatedItems.Count; i++)
            {
                ItemData item = generatedItems[i];
                UIWindow window = CreateItemOptionUIWindow(layoutGroupRoot.transform, item, source);
                RevealProfile profile = GetRevealProfile(item.Rarity);
                bool lastOption = i == generatedItems.Count - 1;

                Sequence seq = PlayOptionAppearAnimation(
                    window,
                    item.Rarity,
                    profile,
                    cumulativeDelay,
                    lastOption ? () => selectionEnabled = true : null);

                activeRevealSequences.Add(seq);
                spawnedOptionWindows.Add(window);

                cumulativeDelay += optionAppearDuration + (profile.AnticipationDuration * 0.5f);
            }

            gameTimeHandler.RequestPause(this);
        }

        private UIWindow CreateItemOptionUIWindow(Transform root, ItemData generatedItem, GameObject source)
        {
            UIWindow optionWindowInstance = resolver.Instantiate(itemOptionWindow, root);

            optionWindowInstance.TryGetElement<Image>("Image").sprite = generatedItem.Icon;
            optionWindowInstance.TryGetElement<TextMeshProUGUI>("Name").text = generatedItem.Name;
            optionWindowInstance.TryGetElement<TextMeshProUGUI>("Description").text = generatedItem.Description;
            optionWindowInstance.TryGetElement<Image>("Border").color = itemSettings.GetRarityColor(generatedItem.Rarity);

            Button button = optionWindowInstance.TryGetElement<Button>("Button");
            button.onClick.AddListener(() => OnOptionSelected(source, generatedItem, optionWindowInstance));

            return optionWindowInstance;
        }

        private void OnOptionSelected(GameObject source, ItemData generatedItem, UIWindow selectedWindow)
        {
            if (!selectionEnabled) return;

            selectionEnabled = false;

            if (source.TryGetComponent(out ItemHandler itemHandler))
            {
                itemHandler.AddItem(generatedItem);
            }

            for (int i = 0; i < spawnedOptionWindows.Count; i++)
            {
                UIWindow window = spawnedOptionWindows[i];

                if (window == null) continue;

                if (window == selectedWindow)
                {
                    runEventBus.Invoke(new OnItemSelectedEvent(this, generatedItem));

                    PlayOptionSelectAnimation(window.gameObject, () =>
                    {
                        PlayOptionDisappearAnimation(window.gameObject);
                        PlayMenuPopOutAnimation(windowInstance.gameObject, CloseOptionsWindow);
                    });
                }
                else
                {
                    PlayOptionDisappearAnimation(window.gameObject);
                }
            }
        }
        private void CloseOptionsWindow()
        {
            for (int i = 0; i < activeRevealSequences.Count; i++)
            {
                if (activeRevealSequences[i].isAlive)
                {
                    activeRevealSequences[i].Stop();
                }
            }
            activeRevealSequences.Clear();

            for (int i = 0; i < activeIdleTweens.Count; i++)
            {
                if (activeIdleTweens[i].isAlive)
                {
                    activeIdleTweens[i].Stop();
                }
            }
            activeIdleTweens.Clear();

            if (windowInstance != null)
            {
                windowInstance.DestroyWindow();
                spawnedOptionWindows.Clear();
            }

            gameTimeHandler.ReleasePause(this);
        }

        private Sequence PlayOptionAppearAnimation(
            UIWindow optionWindow,
            ItemRarity rarity,
            RevealProfile profile,
            float delay,
            Action callback)
        {
            CanvasGroup rootGroup = optionWindow.GetComponent<CanvasGroup>();
            RectTransform cardVisual = optionWindow.TryGetElement<RectTransform>("CardVisual");
            GameObject cardBack = optionWindow.TryGetElement<RectTransform>("CardBack").gameObject;
            GameObject cardFront = optionWindow.TryGetElement<RectTransform>("CardFront").gameObject;
            Image cardBackImage = cardBack.GetComponent<Image>();
            Image borderImage = optionWindow.TryGetElement<Image>("Border");
            Image flashOverlay = optionWindow.TryGetElement<Image>("FlashOverlay");
            Image sheenBar = optionWindow.TryGetElement<Image>("SheenBar");
            CanvasGroup nameGroup = optionWindow.TryGetElement<TextMeshProUGUI>("Name").GetComponent<CanvasGroup>();
            CanvasGroup descGroup = optionWindow.TryGetElement<TextMeshProUGUI>("Description").GetComponent<CanvasGroup>();

            Color rarityColor = itemSettings.GetRarityColor(rarity);
            bool isHighTier = rarity >= ItemRarity.Epic;
            bool isTopTier = rarity >= ItemRarity.Legendary;

            Color neutralBack = new Color(0.16f, 0.16f, 0.21f, 1f);

            rootGroup.alpha = 0f;
            cardVisual.localScale = Vector3.one * 0.65f;
            cardVisual.localEulerAngles = Vector3.zero;
            cardBack.SetActive(true);
            cardFront.SetActive(false);
            cardBackImage.color = neutralBack;
            borderImage.color = new Color(0.18f, 0.18f, 0.22f, 1f);

            Color flashColor = Color.Lerp(rarityColor, Color.white, 0.45f);
            flashColor.a = 0f;
            flashOverlay.color = flashColor;

            RectTransform sheenRect = sheenBar.rectTransform;
            Color sheenColor = Color.Lerp(rarityColor, Color.white, 0.7f);
            sheenColor.a = 0f;
            sheenBar.color = sheenColor;
            sheenRect.localEulerAngles = new Vector3(0f, 0f, -20f);
            sheenRect.anchoredPosition = new Vector2(-260f, 0f);

            nameGroup.alpha = 0f;
            descGroup.alpha = 0f;

            Sequence seq = Sequence.Create(useUnscaledTime: true);

            if (delay > 0f)
            {
                seq.ChainDelay(delay);
            }

            seq.Chain(Tween.Alpha(rootGroup, startValue: 0f, endValue: 1f, duration: 0.12f, ease: Ease.OutSine))
               .Group(Tween.Scale(cardVisual, startValue: Vector3.one * 0.65f, endValue: Vector3.one * 0.96f, duration: 0.16f, ease: Ease.OutCubic));

            if (profile.ShakeStrength > 0f)
            {
                seq.Chain(Tween.ShakeLocalPosition(
                        cardVisual,
                        strength: new Vector3(profile.ShakeStrength, profile.ShakeStrength * 0.6f, 0f),
                        duration: profile.AnticipationDuration,
                        frequency: 28f))
                   .Group(Tween.Scale(cardVisual, endValue: Vector3.one * 1.05f, duration: profile.AnticipationDuration, ease: Ease.InQuad));

                if (isHighTier)
                {
                    Color teaseColor = isTopTier
                        ? itemSettings.GetRarityColor(ItemRarity.Rare)
                        : Color.Lerp(neutralBack, rarityColor, 0.5f);

                    Sequence surge = Sequence.Create(useUnscaledTime: true)
                        .Chain(Tween.Color(
                            cardBackImage,
                            startValue: neutralBack,
                            endValue: teaseColor,
                            duration: profile.AnticipationDuration * 0.45f,
                            ease: Ease.OutQuad))
                        .Chain(Tween.Color(
                            cardBackImage,
                            startValue: teaseColor,
                            endValue: rarityColor,
                            duration: profile.AnticipationDuration * 0.55f,
                            ease: Ease.InExpo));

                    seq.Group(surge);
                }
            }
            else
            {
                seq.ChainDelay(profile.AnticipationDuration);
            }

            seq.Chain(Tween.LocalEulerAngles(
                cardVisual,
                startValue: Vector3.zero,
                endValue: new Vector3(0f, 90f, 0f),
                duration: profile.FlipHalfDuration,
                ease: Ease.InCubic));

            if (profile.EdgeHoldDuration > 0f)
            {
                seq.ChainDelay(profile.EdgeHoldDuration);
            }

            float postSwapY = isTopTier ? -270f : -90f;
            float postSwapZ = isHighTier ? -5f : 0f;

            seq.ChainCallback(() =>
            {
                cardBack.SetActive(false);
                cardFront.SetActive(true);
                borderImage.color = rarityColor;
                cardVisual.localEulerAngles = new Vector3(0f, postSwapY, postSwapZ);

                Tween.Alpha(nameGroup, startValue: 0f, endValue: 1f, duration: 0.14f, ease: Ease.OutSine, startDelay: 0.06f, useUnscaledTime: true);
                Tween.Alpha(descGroup, startValue: 0f, endValue: 1f, duration: 0.16f, ease: Ease.OutSine, startDelay: 0.12f, useUnscaledTime: true);

                if (isHighTier)
                {
                    Color activeSheen = sheenBar.color;
                    activeSheen.a = isTopTier ? 0.55f : 0.32f;
                    sheenBar.color = activeSheen;

                    Tween sheenTween = Tween.UIAnchoredPositionX(
                        sheenRect,
                        startValue: -260f,
                        endValue: 260f,
                        duration: 0.45f,
                        ease: Ease.OutCubic,
                        startDelay: 0.14f,
                        useUnscaledTime: true)
                        .OnComplete(() =>
                        {
                            if (sheenBar == null) return;
                            Color faded = sheenBar.color;
                            faded.a = 0f;
                            sheenBar.color = faded;
                        });

                    activeIdleTweens.Add(sheenTween);
                }

                if (isTopTier)
                {
                    Tween idleSway = Tween.LocalEulerAngles(
                        cardVisual,
                        startValue: new Vector3(0f, 0f, -1.6f),
                        endValue: new Vector3(0f, 0f, 1.6f),
                        duration: 1.4f,
                        ease: Ease.InOutSine,
                        cycles: -1,
                        cycleMode: CycleMode.Yoyo,
                        startDelay: 0.35f,
                        useUnscaledTime: true);

                    activeIdleTweens.Add(idleSway);
                }
            });

            seq.Chain(Tween.LocalEulerAngles(
                    cardVisual,
                    startValue: new Vector3(0f, postSwapY, postSwapZ),
                    endValue: Vector3.zero,
                    duration: profile.FlipHalfDuration * 1.45f,
                    ease: Ease.OutBack))
               .Group(Tween.Scale(cardVisual, startValue: Vector3.one * profile.LandScale, endValue: Vector3.one, duration: 0.24f, ease: Ease.OutBack))
               .Group(Tween.Alpha(flashOverlay, startValue: profile.FlashPeakAlpha, endValue: 0f, duration: 0.28f, ease: Ease.OutQuad))
               .ChainCallback(() => callback?.Invoke());

            return seq;
        }

        private void PlayOptionDisappearAnimation(GameObject window)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: Vector3.zero, duration: 0.3f, ease: Ease.InBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 0f, duration: 0.3f, ease: Ease.InSine));
        }

        private void PlayMenuPopOutAnimation(GameObject window, Action onComplete)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: rectTransform.localScale * 1.05f, duration: 0.15f, ease: Ease.OutQuad))

                .Chain(Tween.Scale(rectTransform, startValue: rectTransform.localScale * 1.05f, endValue: Vector3.zero, duration: 0.2f, ease: Ease.InBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 0f, duration: 0.15f, ease: Ease.InSine))

                .ChainCallback(() => onComplete?.Invoke());
        }

        private void PlayOptionSelectAnimation(GameObject window, Action onAnimationFinish)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: Vector3.one * 1.15f, duration: 0.25f, ease: Ease.OutBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 1f, duration: 0.2f))
                .ChainDelay(0.3f)
                .ChainCallback(() => onAnimationFinish?.Invoke());
        }

        private static RevealProfile GetRevealProfile(ItemRarity rarity) => rarity switch
        {
            ItemRarity.Common => new RevealProfile(0.06f, 0f, 0.09f, 0.00f, 1.04f, 0.25f),
            ItemRarity.Rare => new RevealProfile(0.14f, 2.5f, 0.11f, 0.03f, 1.08f, 0.45f),
            ItemRarity.Epic => new RevealProfile(0.24f, 5f, 0.13f, 0.06f, 1.13f, 0.65f),
            ItemRarity.Legendary => new RevealProfile(0.36f, 8f, 0.15f, 0.10f, 1.18f, 0.85f),
            ItemRarity.Unique => new RevealProfile(0.45f, 11f, 0.16f, 0.13f, 1.22f, 0.95f),
            _ => new RevealProfile(0.06f, 0f, 0.09f, 0.00f, 1.04f, 0.25f)
        };

        private readonly struct RevealProfile
        {
            public readonly float AnticipationDuration;
            public readonly float ShakeStrength;
            public readonly float FlipHalfDuration;
            public readonly float EdgeHoldDuration;
            public readonly float LandScale;
            public readonly float FlashPeakAlpha;

            public RevealProfile(
                float anticipationDuration,
                float shakeStrength,
                float flipHalfDuration,
                float edgeHoldDuration,
                float landScale,
                float flashPeakAlpha)
            {
                AnticipationDuration = anticipationDuration;
                ShakeStrength = shakeStrength;
                FlipHalfDuration = flipHalfDuration;
                EdgeHoldDuration = edgeHoldDuration;
                LandScale = landScale;
                FlashPeakAlpha = flashPeakAlpha;
            }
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