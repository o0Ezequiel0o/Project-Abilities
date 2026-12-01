using UnityEngine;

namespace Zeke.StatusEffects
{
    public class TemplateStatusEffect : StatusEffect<TemplateStatusEffectData>
    {
        public override StatusEffectData Data => effectData;
        private readonly TemplateStatusEffectData effectData;

        private readonly StatusEffectHandler statusEffectHandler;

        private readonly GameObject receiver;
        private readonly GameObject source;

        private float templateVar;

        public TemplateStatusEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source, TemplateStatusEffectData effectData)
        {
            this.statusEffectHandler = statusEffectHandler;

            this.receiver = receiver;
            this.source = source;

            this.effectData = effectData;

            templateVar = effectData.TemplateVar;
        }

        public override void ApplyOverride(TemplateStatusEffectData @override)
        {
            if (@override.TemplateVar > templateVar) templateVar = @override.TemplateVar;
        }

        public override void Initialize() { }

        public override void OnStacksApplied(int stacks) { }

        public override void OnStacksRemoved(int stacks) { }

        public override void OnUpdate() { }

        public override void OnLateUpdate() { }

        public override void OnRemove() { }

        public override void OnDestroy() { }
    }
}