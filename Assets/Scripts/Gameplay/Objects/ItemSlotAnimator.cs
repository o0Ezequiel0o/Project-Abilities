using System;
using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zeke.UI;

namespace Zeke.Items.Animations
{
    [Serializable]
    public class ItemSlotAnimator
    {
        [SerializeField] private ItemSlotAnimationSettings settings;

        private readonly List<Sequence> activeRevealSequences = new List<Sequence>();
        private readonly List<Tween> activeIdleTweens = new List<Tween>();

        public float OptionAppearDuration => settings != null ? settings.OptionAppearDuration : 0.2f;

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

        public void StopAll()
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
            Image sheenBar = optionWindow.TryGetElement<Image>("SheenBar");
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

            RectTransform sheenRect = sheenBar.rectTransform;
            Color sheenColor = Color.Lerp(rarityColor, Color.white, settings.SheenWhiteBlend);
            sheenColor.a = 0f;
            sheenBar.color = sheenColor;
            sheenRect.localEulerAngles = new Vector3(0f, 0f, settings.SheenAngleZ);
            sheenRect.anchoredPosition = new Vector2(-settings.SheenSweepDistance, 0f);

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

            seq.ChainCallback(() =>
            {
                cardBack.SetActive(false);
                cardFront.SetActive(true);
                borderImage.color = rarityColor;
                cardVisual.localEulerAngles = new Vector3(0f, postSwapY, postSwapZ);

                Tween.Alpha(nameGroup, startValue: 0f, endValue: 1f, duration: 0.14f, ease: Ease.OutSine, startDelay: 0.06f, useUnscaledTime: true);
                Tween.Alpha(descGroup, startValue: 0f, endValue: 1f, duration: 0.16f, ease: Ease.OutSine, startDelay: 0.12f, useUnscaledTime: true);

                if (profile.UseSheen)
                {
                    Color activeSheen = sheenBar.color;
                    activeSheen.a = profile.SheenPeakAlpha;
                    sheenBar.color = activeSheen;

                    Tween sheenTween = Tween.UIAnchoredPositionX(
                        sheenRect,
                        startValue: -settings.SheenSweepDistance,
                        endValue: settings.SheenSweepDistance,
                        duration: settings.SheenSweepDuration,
                        ease: Ease.OutCubic,
                        startDelay: settings.SheenStartDelay,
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

                if (profile.UseIdleSway && profile.IdleSwayAngle > 0f)
                {
                    Tween idleSway = Tween.LocalEulerAngles(
                        cardVisual,
                        startValue: new Vector3(0f, 0f, -profile.IdleSwayAngle),
                        endValue: new Vector3(0f, 0f, profile.IdleSwayAngle),
                        duration: settings.IdleSwayHalfCycleDuration,
                        ease: Ease.InOutSine,
                        cycles: -1,
                        cycleMode: CycleMode.Yoyo,
                        startDelay: settings.IdleSwayStartDelay,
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
               .Group(Tween.Alpha(flashOverlay, startValue: profile.FlashPeakAlpha, endValue: 0f, duration: settings.FlashFadeDuration, ease: Ease.OutQuad))
               .ChainCallback(() => callback?.Invoke());

            activeRevealSequences.Add(seq);
            return seq;
        }

        public void PlayDisappear(GameObject window)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: Vector3.zero, duration: 0.3f, ease: Ease.InBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 0f, duration: 0.3f, ease: Ease.InSine));
        }

        public void PlayMenuPopOut(GameObject window, Action onComplete)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: rectTransform.localScale * 1.05f, duration: 0.15f, ease: Ease.OutQuad))
                .Chain(Tween.Scale(rectTransform, startValue: rectTransform.localScale * 1.05f, endValue: Vector3.zero, duration: 0.2f, ease: Ease.InBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 0f, duration: 0.15f, ease: Ease.InSine))
                .ChainCallback(() => onComplete?.Invoke());
        }

        public void PlaySelect(GameObject window, Action onAnimationFinish)
        {
            RectTransform rectTransform = window.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = window.GetComponent<CanvasGroup>();

            Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(rectTransform, startValue: rectTransform.localScale, endValue: Vector3.one * 1.15f, duration: 0.25f, ease: Ease.OutBack))
                .Group(Tween.Alpha(canvasGroup, startValue: canvasGroup.alpha, endValue: 1f, duration: 0.2f))
                .ChainDelay(0.3f)
                .ChainCallback(() => onAnimationFinish?.Invoke());
        }
    }
}