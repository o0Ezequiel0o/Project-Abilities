using PrimeTween;
using System;
using UnityEngine;

namespace Zeke.Shaders.Animations.Items
{
    [Serializable]
    public abstract class ItemOptionShaderOverlay : ShaderOverlay
    {
        public abstract Tween Play(ItemSlotOverlayContext context);
    }

    public struct ItemSlotOverlayContext
    {
        public Material material;
        public Color rarityColor;
    }
}