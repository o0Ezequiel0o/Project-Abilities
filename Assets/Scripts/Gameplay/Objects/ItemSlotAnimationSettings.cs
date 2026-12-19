using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Items.Animations
{
    [CreateAssetMenu(fileName = "Item Slot Animation Settings", menuName = "Item/Animation/New Animation Settings")]
    public class ItemSlotAnimationSettings : ScriptableObject
    {
        [field: Header("Option Spawning")]
        [field: SerializeField] public float OptionAppearDuration { get; private set; } = 0.2f;

        [field: Header("Hidden State & Tint")]
        [field: SerializeField] public Color NeutralBackColor { get; private set; } = new Color(0.16f, 0.16f, 0.21f, 1f);
        [field: SerializeField] public Color HiddenBorderColor { get; private set; } = new Color(0.18f, 0.18f, 0.22f, 1f);
        [field: SerializeField, Range(0f, 1f)] public float FlashWhiteBlend { get; private set; } = 0.45f;
        [field: SerializeField, Range(0f, 1f)] public float SheenWhiteBlend { get; private set; } = 0.7f;

        [field: Header("Impact & Sheen")]
        [field: SerializeField] public float FlashFadeDuration { get; private set; } = 0.28f;
        [field: SerializeField] public float SheenAngleZ { get; private set; } = -20f;
        [field: SerializeField] public float SheenSweepDistance { get; private set; } = 260f;
        [field: SerializeField] public float SheenSweepDuration { get; private set; } = 0.45f;
        [field: SerializeField] public float SheenStartDelay { get; private set; } = 0.14f;

        [field: Header("Idle Sway")]
        [field: SerializeField] public float IdleSwayHalfCycleDuration { get; private set; } = 1.4f;
        [field: SerializeField] public float IdleSwayStartDelay { get; private set; } = 0.35f;

        [SerializeField] private Dictionary<ItemRarity, ItemRevealProfile> revealProfiles = new Dictionary<ItemRarity, ItemRevealProfile>
        {
            {
                ItemRarity.Common,
                new ItemRevealProfile
                {
                    AnticipationDuration = 0.06f,
                    ShakeStrength = 0f,
                    FlipHalfDuration = 0.09f,
                    EdgeHoldDuration = 0.00f,
                    LandScale = 1.04f,
                    FlashPeakAlpha = 0.25f
                }
            },
            {
                ItemRarity.Rare,
                new ItemRevealProfile
                {
                    AnticipationDuration = 0.14f,
                    ShakeStrength = 2.5f,
                    FlipHalfDuration = 0.11f,
                    EdgeHoldDuration = 0.03f,
                    LandScale = 1.08f,
                    FlashPeakAlpha = 0.45f
                }
            },
            {
                ItemRarity.Epic,
                new ItemRevealProfile
                {
                    AnticipationDuration = 0.24f,
                    ShakeStrength = 5f,
                    FlipHalfDuration = 0.13f,
                    EdgeHoldDuration = 0.06f,
                    LandScale = 1.13f,
                    FlashPeakAlpha = 0.65f,
                    UseColorSurge = true,
                    UseTeaseRarity = true,
                    TeaseRarity = ItemRarity.Rare,
                    ExtraSpin = false,
                    PostSwapTiltZ = -5f,
                    UseSheen = true,
                    SheenPeakAlpha = 0.32f,
                    UseIdleSway = false,
                    IdleSwayAngle = 0f
                }
            },
            {
                ItemRarity.Legendary,
                new ItemRevealProfile
                {
                    AnticipationDuration = 0.36f,
                    ShakeStrength = 8f,
                    FlipHalfDuration = 0.15f,
                    EdgeHoldDuration = 0.10f,
                    LandScale = 1.18f,
                    FlashPeakAlpha = 0.85f,
                    UseColorSurge = true,
                    UseTeaseRarity = true,
                    TeaseRarity = ItemRarity.Epic,
                    ExtraSpin = true,
                    PostSwapTiltZ = -5f,
                    UseSheen = true,
                    SheenPeakAlpha = 0.55f,
                    UseIdleSway = true,
                    IdleSwayAngle = 1.6f
                }
            },
            {
                ItemRarity.Unique,
                new ItemRevealProfile
                {
                    AnticipationDuration = 0.45f,
                    ShakeStrength = 11f,
                    FlipHalfDuration = 0.16f,
                    EdgeHoldDuration = 0.13f,
                    LandScale = 1.22f,
                    FlashPeakAlpha = 0.95f,
                    UseColorSurge = true,
                    UseTeaseRarity = true,
                    TeaseRarity = ItemRarity.Legendary,
                    ExtraSpin = true,
                    PostSwapTiltZ = -5f,
                    UseSheen = true,
                    SheenPeakAlpha = 0.55f,
                    UseIdleSway = true,
                    IdleSwayAngle = 1.6f
                }
            }
        };

        public ItemRevealProfile GetRevealProfile(ItemRarity rarity)
        {
            if (revealProfiles != null && revealProfiles.TryGetValue(rarity, out ItemRevealProfile profile))
            {
                return profile;
            }

            return new ItemRevealProfile
            {
                AnticipationDuration = 0.06f,
                ShakeStrength = 0f,
                FlipHalfDuration = 0.09f,
                EdgeHoldDuration = 0.00f,
                LandScale = 1.04f,
                FlashPeakAlpha = 0.25f
            };
        }
    }
}