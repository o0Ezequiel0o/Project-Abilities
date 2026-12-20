using PrimeTween;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Zeke.Shaders.Animations.Items
{
    [Serializable]
    public class ItemOptionSheenOverlay : ItemOptionShaderOverlay
    {
        private const string SheenColorName = "sheenColor";
        private const string SheenProgressName = "sheenProgress";
        private const string SheenWidthName = "sheenWidth";
        private const string AngleName = "angle";

        private static readonly int SheenColorId = Shader.PropertyToID(SheenColorName);
        private static readonly int SheenProgressId = Shader.PropertyToID(SheenProgressName);
        private static readonly int SheenWidthId = Shader.PropertyToID(SheenWidthName);
        private static readonly int AngleId = Shader.PropertyToID(AngleName);

        private static readonly ShaderPropertyRequirement[] Requirements =
        {
            new ShaderPropertyRequirement(SheenColorName, ShaderPropertyType.Color),
            new ShaderPropertyRequirement(SheenProgressName, ShaderPropertyType.Float),
            new ShaderPropertyRequirement(SheenWidthName, ShaderPropertyType.Float),
            new ShaderPropertyRequirement(AngleName, ShaderPropertyType.Float)
        };

        [Header("Color")]
        [SerializeField, Range(0f, 1f)] private float whiteBlend = 0.7f;
        [SerializeField, Range(0f, 1f)] private float peakAlpha = 0.5f;

        [Header("Transform")]
        [SerializeField] private float width = 0.18f;
        [SerializeField] private float angle = -20f;

        [Header("Progress")]
        [SerializeField] private float startProgress = -1f;
        [SerializeField] private float endProgress = 1f;

        [Header("Time")]
        [SerializeField] private float duration = 0.45f;
        [SerializeField] private float startDelay = 0.14f;

        public override IReadOnlyList<ShaderPropertyRequirement> RequiredProperties => Requirements;

        public override void Setup(Material material, Color rarityColor)
        {
            base.Setup(material, rarityColor);

            if (material == null) return;

            Color sheenColor = Color.Lerp(rarityColor, Color.white, whiteBlend);
            sheenColor.a = peakAlpha;

            material.SetColor(SheenColorId, sheenColor);
            material.SetFloat(SheenWidthId, width);
            material.SetFloat(AngleId, angle);
            material.SetFloat(SheenProgressId, startProgress);

        }

        public override Tween Play(ItemSlotOverlayContext context)
        {
            Material material = context.material;

            if (material == null) return default;

            Tween sweep = Tween.MaterialProperty(
                material,
                SheenProgressId,
                startValue: startProgress,
                endValue: endProgress,
                duration: duration,
                ease: Ease.OutCubic,
                startDelay: startDelay,
                useUnscaledTime: true);

            return sweep;
        }
    }
}