using System;
using UnityEngine;

namespace Zeke.Items.Animations
{
    [Serializable]
    public struct ItemRevealProfile
    {
        [Header("Timing & Shake")]
        public float AnticipationDuration;
        public float ShakeStrength;
        public float FlipHalfDuration;
        public float EdgeHoldDuration;

        [Header("Impact & Flash")]
        public float LandScale;
        [Range(0f, 1f)] public float FlashPeakAlpha;

        [Header("High-Tier Flourishes")]
        public bool UseColorSurge;
        public bool UseTeaseRarity;
        public ItemRarity TeaseRarity;
        public bool ExtraSpin;
        public float PostSwapTiltZ;
        public bool UseSheen;
        [Range(0f, 1f)] public float SheenPeakAlpha;
        public bool UseIdleSway;
        public float IdleSwayAngle;
    }
}