using UnityEngine;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Blood Tank", menuName = "Item/Items/BloodTank", order = 1)]
    public class BloodTankItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public float DamageReductionRatio { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat HealthInheritRatio { get; private set; }

        [field: Header("Visual")]
        [field: SerializeField] public StatusEffectData IndicatorEffect { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    damageReductionRatio = DamageReductionRatio,
                    healthInheritRatio = HealthInheritRatio,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new BloodTankItem(this, source);
        }
    }
}