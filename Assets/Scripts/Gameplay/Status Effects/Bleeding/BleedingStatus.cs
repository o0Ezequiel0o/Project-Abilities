using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

namespace Zeke.StatusEffects
{
    public class BleedingStatus : StatusEffect<BleedingStatusData>
    {
        public override StatusEffectData Data => effectData;
        private readonly BleedingStatusData effectData;

        private readonly StatusEffectHandler statusEffectHandler;

        private Damageable damageable;

        private readonly GameObject receiver;
        private readonly GameObject source;

        private float timer = 0f;
        private int currentTicks;

        private int ticks;
        private float tickTime;

        private IStackStat maxHealthRatio;
        private IStackStat maxDamage;

        private StatusEffectParticlesPool particlesPool;

        public BleedingStatus(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source, BleedingStatusData effectData)
        {
            this.statusEffectHandler = statusEffectHandler;

            this.receiver = receiver;
            this.source = source;

            this.effectData = effectData;

            ticks = effectData.Ticks;
            tickTime = effectData.TickTime;

            maxHealthRatio = effectData.MaxHealthRatio;
            maxDamage = effectData.MaxDamage;
        }

        [Inject]
        public void Construct(StatusEffectParticlesPool particlesPool)
        {
            this.particlesPool = particlesPool;
        }

        public override void ApplyOverride(BleedingStatusData @override)
        {
            if (@override.Ticks > ticks) ticks = @override.Ticks;
            if (@override.TickTime < tickTime) tickTime = @override.TickTime;

            if (@override.MaxHealthRatio.IsHigher(maxHealthRatio, stacks)) maxHealthRatio = @override.MaxHealthRatio;
            if (@override.MaxDamage.IsHigher(maxDamage, stacks)) maxDamage = @override.MaxDamage;
        }

        public override void Initialize()
        {
            if (!receiver.TryGetComponent(out damageable) || ticks <= 0)
            {
                statusEffectHandler.RemoveEffect(this);
            }
        }

        public override void OnStacksApplied(int stacks) { }

        public override void OnStacksRemoved(int stacks) { }

        public override void OnUpdate()
        {
            timer += Time.deltaTime;

            if (timer >= tickTime)
            {
                float damage = damageable.Health.Max.Value * maxHealthRatio.GetValue(stacks);
                damage = Mathf.Min(damage, maxDamage.GetValue(stacks));
                DamageInfo damageInfo = new DamageInfo(damage, 0f, 0f) { hit = false };
                damageable.DealDamage(damageInfo, new DamageableEventSource(source, Tag.None));
                SpawnBloodStain();
                UpdateTicks();
            }
        }

        public override void OnLateUpdate() { }
    
        public override void OnRemove() { }

        public override void OnDestroy() { }

        private void SpawnBloodStain()
        {
            ParticleController newBloodStain = particlesPool.Get(effectData.StainParticles);
            newBloodStain.transform.position = receiver.transform.position;
            newBloodStain.gameObject.SetActive(true);
            newBloodStain.TriggerParticles();
        }

        private void UpdateTicks()
        {
            currentTicks += 1;
            timer = 0f;

            if (currentTicks >= ticks)
            {
                statusEffectHandler.RemoveEffect(this, 1);
                currentTicks = 0;
            }
        }
    }
}