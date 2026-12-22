using System.Collections.Generic;
using UnityEngine;

namespace Zeke.DamageSystem.VFX
{
    [CreateAssetMenu(fileName = "Damage Numbers Config", menuName = "Damage System/DamageNumbers/Config", order = 1)]
    public class DamageNumbersConfig : ScriptableObject
    {
        [field: Header("Settings")]
        [field: SerializeField] public Color DefaultDamageColor { get; private set; } = Color.red;
        [SerializeField] private Color defaultHealColor;

        [SerializeField] private Dictionary<HealthType, Color> healColors = new Dictionary<HealthType, Color>();

        [field: Header("Despawning")]
        [field: SerializeField, Range(0f, 1f)] public float AlphaStartTime { get; private set; } = 0.7f;
        [field: SerializeField, Range(0f, 1f)] public float StartAlpha { get; private set; } = 1f;

        [field: Header("Animation")]
        [field: SerializeField] public float FloatSpeed { get; private set; } = 5f;

        public Color GetHealColor(HealthType healthType)
        {
            if (healColors.TryGetValue(healthType, out Color color))
            {
                return color;
            }

            return defaultHealColor;
        }

        public bool AddLayerHealColor(HealthType healthType, Color color)
        {
            return healColors.TryAdd(healthType, color);
        }
    }
}