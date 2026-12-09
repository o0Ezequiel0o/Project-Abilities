using UnityEngine;

namespace Zeke.StatusEffects
{
    [CreateAssetMenu(fileName = "Status Effect Template", menuName = "ScriptableObjects/Status Effects/TemplateStatusEffectData", order = 1)]
    public class TemplateStatusEffectData : StatusEffectData<TemplateStatusEffectData>
    {
        [field: SerializeField] public float TemplateVar { private set; get; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    templateVar = TemplateVar
                });
            }
        }

        public override StatusEffect CreateEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source)
        {
            return new TemplateStatusEffect(statusEffectHandler, receiver, source, this);
        }
    }
}