using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

namespace Zeke.StatusEffects
{
    public class BurningStatus : StatusEffect<BurningStatusData>
    {
        public override StatusEffectData Data => effectData;
        private readonly BurningStatusData effectData;

        private readonly StatusEffectHandler statusEffectHandler;

        private readonly GameObject receiver;
        private readonly GameObject source;

        private Damageable damageable;

        private int currentTicks = 0;
        private float timer = 0f;

        private ParticleController particles;
        private ParticleController trailParticles;

        private readonly StatMultiplier damageReceivedMultiplier = new StatMultiplier(1);

        private int damage;

        private float tickTime;
        private int ticks;

        private readonly int stacksRequired;
        private readonly float increasePerStacksRequired;

        private RunDifficultyHandler runDifficultyHandler;
        private StatusEffectParticlesPool particlesPool;

        public BurningStatus(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source, BurningStatusData effectData)
        {
            this.statusEffectHandler = statusEffectHandler;

            this.receiver = receiver;
            this.source = source;

            this.effectData = effectData;

            damage = effectData.Damage;

            tickTime = effectData.TickTime;
            ticks = effectData.Ticks;

            stacksRequired = effectData.StacksRequired;
            increasePerStacksRequired = effectData.IncreasePerStacksRequired;
        }

        [Inject]
        public void Construct(RunDifficultyHandler runDifficultyHandler, StatusEffectParticlesPool particlesPool)
        {
            this.runDifficultyHandler = runDifficultyHandler;
            this.particlesPool = particlesPool;
        }

        public override void ApplyOverride(BurningStatusData @override)
        {
            if (@override.Damage > damage) damage = @override.Damage;
            if (@override.TickTime < tickTime) tickTime = @override.TickTime;
            if (@override.Ticks > ticks) ticks = @override.Ticks;

            //stacksRequired and increasePerStackRequired is very specific
        }

        public override void Initialize()
        {
            if (!receiver.TryGetComponent(out damageable) || ticks <= 0)
            {
                statusEffectHandler.RemoveEffect(this);
            }
            else
            {
                damageable.DamageReceivedMultiplier.AddMultiplier(damageReceivedMultiplier);
            }

            particles = particlesPool.Get(effectData.Particles);
            trailParticles = particlesPool.Get(effectData.TrailParticles);

            particles.transform.position = Vector3.zero;
            trailParticles.transform.position = Vector3.zero;

            particles.gameObject.SetActive(true);
            trailParticles.gameObject.SetActive(true);

            particles.TriggerParticles();
            trailParticles.TriggerParticles();
        }

        public override void OnStacksApplied(int stacks)
        {
            damageReceivedMultiplier.UpdateMultiplier(CalculateDamageReceivedMultiplier());
        }

        public override void OnStacksRemoved(int stacks)
        {
            damageReceivedMultiplier.UpdateMultiplier(CalculateDamageReceivedMultiplier());
        }

        public override void OnUpdate()
        {
            timer += Time.deltaTime;

            if (timer >= tickTime)
            {
                float scaledDamage = damage * (1 + runDifficultyHandler.Difficulty);
                DamageInfo damageInfo = new DamageInfo(scaledDamage, 0f, 0f) { hit = false };
                damageable.DealDamage(damageInfo, new DamageableEventSource(source, Tag.None));
                UpdateTicks();
            }
        }

        public override void OnLateUpdate()
        {
            if (particles != null)
            {
                particles.transform.position = receiver.transform.position;
            }

            if (trailParticles != null)
            {
                trailParticles.transform.position = receiver.transform.position;
            }
        }

        public override void OnRemove()
        {
            if (particles != null)
            {
                particles.StopParticles();
            }
            if (trailParticles != null)
            {
                trailParticles.StopParticles();
            }

            damageable.DamageReceivedMultiplier.RemoveMultiplier(damageReceivedMultiplier);
        }

        public override void OnDestroy()
        {
            if (particles != null)
            {
                particles.StopParticles();
            }

            if (trailParticles != null)
            {
                trailParticles.StopParticles();
            }

            damageable.DamageReceivedMultiplier.RemoveMultiplier(damageReceivedMultiplier);
        }

        private void UpdateTicks()
        {
            currentTicks += 1;
            timer = 0f;

            if (currentTicks >= effectData.Ticks)
            {
                statusEffectHandler.RemoveEffect(this, 1);
                currentTicks = 0;
            }
        }

        private float CalculateDamageReceivedMultiplier()
        {
            return 1f + (Mathf.FloorToInt(stacks / stacksRequired) * increasePerStacksRequired);
        }
    }
}