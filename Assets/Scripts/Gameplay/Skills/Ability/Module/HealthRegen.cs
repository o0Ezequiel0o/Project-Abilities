using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

namespace Zeke.Abilities.Modules
{
    public class HealthRegen : AbilityModule, IActiveTickableModule
    {
        private readonly HealthRegenData data;

        protected readonly Stat amount;
        protected readonly Stat interval;

        protected GameObject source;
        private Damageable damageable;

        private float timer = 0f;

        public HealthRegen(HealthRegenData data, Stat amount, Stat interval)
        {
            this.data = data;
            this.amount = amount;
            this.interval = interval;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.source = source;
            damageable = source.GetComponent<Damageable>();
            ticker.RegisterActiveTickable(this);
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding) { }

        public void UpdateActive()
        {
            timer += Time.deltaTime;

            if (timer > interval.Value)
            {
                OnHealthRegenTick();
                timer = 0f;
            }
        }

        public virtual void OnHealthRegenTick()
        {
            if (damageable != null)
            {
                HealInfo heal = new HealInfo(amount.Value, data.ProcCoefficient, data.HealthType);
                damageable.GiveHealing(heal, new DamageableEventSource(source, source, Tag.None));
            }
        }

        public override void Upgrade(int levels)
        {
            amount.Upgrade(levels);
            interval.Upgrade(levels);
        }
    }
}