using UnityEngine;
using Zeke.Projectiles;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Magnetic Boots", menuName = "Item/Items/MagneticBoots", order = 1)]
    public class MagneticBootsItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public HomingOrbProjectile Prefab { get; private set; }
        [field: SerializeField] public float DistanceRequired { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat OrbDamage { get; private set; }

        [field: Space]

        [field: SerializeField] public int OrbPierce { get; private set; }
        [field: SerializeField] public float OrbSpeed { get; private set; }
        [field: SerializeField] public float OrbRange { get; private set; }

        [field: Space]

        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;
        [field: SerializeField] public float Knockback { get; private set; } = 0f;

        [field: Space]
        [field: SerializeField] public LayerMask TargetLayers { get; private set; }
        [field: SerializeField] public float FindTargetRange { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    distanceRequired = DistanceRequired,
                    orbDamage = OrbDamage,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new MagneticBootsItem(this, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{OrbDamage.GetValue(stacks):0.##}</style> orb damage.";
        }
    }
}