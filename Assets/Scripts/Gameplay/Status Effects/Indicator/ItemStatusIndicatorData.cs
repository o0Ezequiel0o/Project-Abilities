using UnityEngine;

namespace Zeke.StatusEffects
{
    [CreateAssetMenu(fileName = "Item Status Indicator", menuName = "ScriptableObjects/Status Effects/new Item Status Indicator", order = 1)]
    public class ItemStatusIndicatorData : StatusEffectData<ItemStatusIndicatorData>
    {
        public override string Description => description.GetLocalizedString();

        public override StatusEffect CreateEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source)
        {
            return new ItemStatusIndicator(statusEffectHandler, receiver, source, this);
        }
    }
}