using PrimeTween;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zeke.Shaders.Animations;
using Zeke.Shaders.Animations.Items;
using Zeke.UI;

namespace Zeke.Items.Animations
{
    [Serializable]
    public class ItemSlotAnimator
    {
        [SerializeField] private ItemSlotAnimationSettings settings;

        public event Action<ItemRarity> OnRevealStart;
        public event Action<ItemRarity> OnRevealEnd;

        private readonly List<Sequence> activeSequences = new List<Sequence>();
        private readonly List<Tween> activeTweens = new List<Tween>();

        public float OptionAppearDuration => settings != null ? settings.OptionAppearDuration : 0.2f;

        private readonly struct SpawnedOverlay
        {
            public readonly ItemOptionShaderOverlay Effect;
            public readonly Material Material;

            public SpawnedOverlay(ItemOptionShaderOverlay effect, Material material)
            {
                Effect = effect;
                Material = material;
            }
        }

        public ItemRevealProfile GetRevealProfile(ItemRarity rarity)
        {
            if (settings != null)
            {
                return settings.GetRevealProfile(rarity);
            }

            return new ItemRevealProfile
            {
                AnticipationDuration = 0.06f,
                ShakeStrength = 0f,
                FlipHalfDuration = 0.09f,
                EdgeHoldDuration = 0f,
                LandScale = 1.04f,
                FlashPeakAlpha = 0.25f
            };
        }

        public void StopTweens()
        {
            for (int i = 0; i < activeSequences.Count; i++)
            {
                if (activeSequences[i].isAlive)
                {
                    activeSequences[i].Stop();
                }
            }

            for (int i = 0; i < activeTweens.Count; i++)
            {
                if (activeTweens[i].isAlive)
                {
                    activeTweens[i].Stop();
                }
            }

            activeSequences.Clear();
            activeTweens.Clear();
        }

        private List<SpawnedOverlay> CreateOverlays(Transform cardFrontTransform, ItemRevealProfile profile, Color rarityColor)
        {
            List<SpawnedOverlay> spawned = new List<SpawnedOverlay>();
            if (profile.OverlayEffects == null) return spawned;

            for (int i = 0; i < profile.OverlayEffects.Count; i++)
            {
                ItemOptionShaderOverlay effect = profile.OverlayEffects[i];
                if (effect == null) continue;

                Material material = effect.CreateMaterial();
                if (material == null) continue;

                effect.Setup(material, rarityColor);

                GameObject overlayGo = new GameObject($"Overlay_{effect.GetType().Name}", typeof(RectTransform), typeof(Image), typeof(RuntimeMaterialOwner));
                overlayGo.transform.SetParent(cardFrontTransform, worldPositionStays: false);
                overlayGo.transform.SetAsLastSibling();

                overlayGo.GetComponent<RuntimeMaterialOwner>().Initialize(material);

                RectTransform rect = overlayGo.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.pivot = new Vector2(0.5f, 0.5f);

                Image image = overlayGo.GetComponent<Image>();
                image.material = material;
                image.raycastTarget = false;

                spawned.Add(new SpawnedOverlay(effect, material));
            }

            return spawned;
        }

        public Sequence PlayReveal(UIWindow optionWindow, ItemRarity rarity, ItemRevealProfile profile, ItemSettings itemSettings, float delay, Action callback)
        {
            CanvasGroup rootGroup = optionWindow.GetComponent<CanvasGroup>();
            RectTransform cardVisual = optionWindow.TryGetElement<RectTransform>("CardVisual");
            GameObject cardBack = optionWindow.TryGetElement<RectTransform>("CardBack").gameObject;
            GameObject cardFront = optionWindow.TryGetElement<RectTransform>("CardFront").gameObject;
            Image cardBackImage = cardBack.GetComponent<Image>();
            Image borderImage = optionWindow.TryGetElement<Image>("Border");
            Image flashOverlay = optionWindow.TryGetElement<Image>("FlashOverlay");
            CanvasGroup nameGroup = optionWindow.TryGetElement<TextMeshProUGUI>("Name").GetComponent<CanvasGroup>();
            CanvasGroup descGroup = optionWindow.TryGetElement<TextMeshProUGUI>("Description").GetComponent<CanvasGroup>();

            Color rarityColor = itemSettings.GetRarityColor(rarity);
            Color neutralBack = settings.NeutralBackColor;

            rootGroup.alpha = 0f;
            cardVisual.localScale = Vector3.one * 0.65f;
            cardVisual.localEulerAngles = Vector3.zero;
            cardBack.SetActive(true);
            cardFront.SetActive(false);
            cardBackImage.color = neutralBack;
            borderImage.color = settings.HiddenBorderColor;

            Color flashColor = Color.Lerp(rarityColor, Color.white, settings.FlashWhiteBlend);
            flashColor.a = 0f;
            flashOverlay.color = flashColor;

            nameGroup.alpha = 0f;
            descGroup.alpha = 0f;

            List<SpawnedOverlay> spawnedOverlays = CreateOverlays(cardFront.transform, profile, rarityColor);

            Sequence seq = Sequence.Create(useUnscaledTime: true);

            if (delay > 0f)
            {
                seq.ChainDelay(delay);
            }

            seq.ChainCallback(this, target => target.OnRevealStart?.Invoke(rarity));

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

                if (profile.UseColorSurge)
                {
                    Color teaseColor = profile.UseTeaseRarity
                        ? itemSettings.GetRarityColor(profile.TeaseRarity)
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

                    activeSequences.Add(surge);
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

            float postSwapY = profile.ExtraSpin ? -270f : -90f;
            float postSwapZ = profile.PostSwapTiltZ;

            seq.ChainCallback(cardVisual, target =>
            {
                cardBack.SetActive(false);
                cardFront.SetActive(true);
                borderImage.color = rarityColor;
                target.localEulerAngles = new Vector3(0f, postSwapY, postSwapZ);

                OnRevealEnd?.Invoke(rarity);

                activeTweens.Add(Tween.Alpha(nameGroup, startValue: 0f, endValue: 1f, duration: 0.14f, ease: Ease.OutSine, startDelay: 0.06f, useUnscaledTime: true));
                activeTweens.Add(Tween.Alpha(descGroup, startValue: 0f, endValue: 1f, duration: 0.16f, ease: Ease.OutSine, startDelay: 0.12f, useUnscaledTime: true));

                for (int i = 0; i < spawnedOverlays.Count; i++)
                {
                    SpawnedOverlay overlay = spawnedOverlays[i];
                    ItemSlotOverlayContext context = new ItemSlotOverlayContext() { material = overlay.Material, rarityColor = rarityColor };
                    Tween effectTween = overlay.Effect.Play(context);
                    if (effectTween.isAlive)
                    {
                        activeTweens.Add(effectTween);
                    }
                }

                if (profile.UseIdleSway && profile.IdleSwayAngle > 0f)
                {
                    Tween idleSway = Tween.LocalEulerAngles(
                        target,
                        startValue: new Vector3(0f, 0f, -profile.IdleSwayAngle),
                        endValue: new Vector3(0f, 0f, profile.IdleSwayAngle),
                        duration: settings.IdleSwayHalfCycleDuration,
                        ease: Ease.InOutSine,
                        cycles: -1,
                        cycleMode: CycleMode.Yoyo,
                        startDelay: settings.IdleSwayStartDelay,
                        useUnscaledTime: true);

                    activeTweens.Add(idleSway);
                }
            });

            seq.Chain(Tween.LocalEulerAngles(
                    cardVisual,
                    startValue: new Vector3(0f, postSwapY, postSwapZ),
                    endValue: Vector3.zero,
                    duration: profile.FlipHalfDuration * 1.45f,
                    ease: Ease.OutBack))
               .Group(Tween.Scale(cardVisual, startValue: Vector3.one * profile.LandScale, endValue: Vector3.one, duration: 0.24f, ease: Ease.OutBack))
               .Group(Tween.Alpha(flashOverlay, startValue: profile.FlashPeakAlpha, endValue: 0f, duration: settings.FlashFadeDuration, ease: Ease.OutQuad))
               .ChainCallback(optionWindow, _ => callback?.Invoke());

            activeSequences.Add(seq);
            return seq;
        }

        public void PlayDisappear(GameObject window)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence seq = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: Vector3.zero, duration: 0.3f, ease: Ease.InBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 0f, duration: 0.3f, ease: Ease.InSine));

            activeSequences.Add(seq);
        }

        public void PlayMenuPopOut(GameObject window, Action onComplete)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence seq = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: rectTransform.localScale * 1.05f, duration: 0.15f, ease: Ease.OutQuad))
                .Chain(Tween.Scale(rectTransform, startValue: rectTransform.localScale * 1.05f, endValue: Vector3.zero, duration: 0.2f, ease: Ease.InBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 0f, duration: 0.15f, ease: Ease.InSine))
                .ChainCallback(window, _ => onComplete?.Invoke());

            activeSequences.Add(seq);
        }

        public void PlaySelect(GameObject window, Action onAnimationFinish)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence seq = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: Vector3.one * 1.15f, duration: 0.25f, ease: Ease.OutBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 1f, duration: 0.2f))
                .ChainDelay(0.3f)
                .ChainCallback(window, _ => onAnimationFinish?.Invoke());

            activeSequences.Add(seq);
        }
    }
}