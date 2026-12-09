using UnityEngine;
using Zeke.Abilities;
using Zeke.Entities;
using Zeke.Stats;

namespace Zeke.StatusEffects
{
    public class StunStatusEffect : StatusEffect<StunStatusEffectData>
    {
        public override StatusEffectData Data => effectData;
        private readonly StunStatusEffectData effectData;

        private readonly StatusEffectHandler statusEffectHandler;

        private readonly GameObject receiver;
        private readonly GameObject source;

        private float duration;
        private float timer = 0f;

        private readonly Stat.Multiplier zeroMultiplier = new Stat.Multiplier(0f);
        private readonly AbilityLock abilityLock = new AbilityLock(Ability.AbilityTypes);

        private EntityMove entityMove;
        private EntityAim entityAim;

        private AbilityController abilityController;

        public StunStatusEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source, StunStatusEffectData effectData)
        {
            this.statusEffectHandler = statusEffectHandler;

            this.receiver = receiver;
            this.source = source;

            this.effectData = effectData;

            duration = effectData.Duration;
        }

        public override void ApplyOverride(StunStatusEffectData @override)
        {
            if (@override.Duration > timer) timer = @override.Duration;
            if (@override.Duration > duration) duration = @override.Duration;
        }

        public override void Initialize()
        {
            if (receiver.TryGetComponent(out entityMove))
            {
                entityMove.MoveSpeed.AddMultiplier(zeroMultiplier);
                entityMove.StopMoving();
            }
            if (receiver.TryGetComponent(out entityAim))
            {
                entityAim.RotationSpeed.AddMultiplier(zeroMultiplier);
                entityAim.StopAiming();
            }
            if (receiver.TryGetComponent(out abilityController))
            {
                abilityController.AddAbilityLock(abilityLock);
            }
        }

        public override void OnStacksApplied(int stacks) { }

        public override void OnStacksRemoved(int stacks) { }

        public override void OnUpdate()
        {
            timer += Time.deltaTime;

            if (timer >= duration)
            {
                statusEffectHandler.RemoveEffect(this);
            }
        }

        public override void OnLateUpdate() { }

        public override void OnRemove()
        {
            if (entityMove != null)
            {
                entityMove.MoveSpeed.RemoveMultiplier(zeroMultiplier);
            }
            if (entityAim != null)
            {
                entityAim.RotationSpeed.RemoveMultiplier(zeroMultiplier);
            }
            if (abilityController != null)
            {
                abilityController.RemoveAbilityLock(abilityLock);
            }
        }

        public override void OnDestroy() { }
    }
}