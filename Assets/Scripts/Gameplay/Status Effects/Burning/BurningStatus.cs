using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.StatusEffects
{
    public class BurningStatus : StatusEffect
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

        private readonly Stat.Multiplier damageReceivedMultiplier = new Stat.Multiplier(1);

        public BurningStatus(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source, BurningStatusData effectData)
        {
            this.statusEffectHandler = statusEffectHandler;

            this.receiver = receiver;
            this.source = source;

            this.effectData = effectData;
        }

        public override void Initialize()
        {
            if (!receiver.TryGetComponent(out damageable) || effectData.Ticks <= 0)
            {
                statusEffectHandler.RemoveEffect(this);
            }
            else
            {
                damageable.DamageReceivedMultiplier.AddMultiplier(damageReceivedMultiplier);
            }

            particles = StatusEffectParticlesPool.Instance.Get(effectData.Particles);
            trailParticles = StatusEffectParticlesPool.Instance.Get(effectData.TrailParticles);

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

            if (timer >= effectData.TickTime)
            {
                float damage = effectData.Damage * (1 + Run.Instance.Difficulty);
                DamageInfo damageInfo = new DamageInfo(damage, 0f, 0f) { hit = false };
                damageable.DealDamage(damageInfo, source, null);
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
            return 1f + (Mathf.FloorToInt(stacks / effectData.StacksRequired) * effectData.IncreasePerStacksRequired);
        }
    }
}