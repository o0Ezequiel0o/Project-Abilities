using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

namespace Zeke.Abilities.Modules.Characters
{
    public class Overclock : AbilityModule, IActiveTickableModule
    {
        private readonly OverclockData data;

        private Ability ability;
        private GameObject source;
        private Damageable damageable;
        private AbilityController controller;

        private readonly Stat shieldUsageRatio;
        private readonly Stat baseRechargeRatioBoost;
        private readonly Stat rechargeRatioPerShield;

        private float timer = 0f;
        private int currentTick = 0;

        private bool disableNextTick = false;
        private bool hasRequiredComponents = false;

        private readonly StatMultiplier multiplier = new StatMultiplier(1f);

        public Overclock(OverclockData data, Stat shieldUsageRatio, Stat baseRechargeRatioBoost, Stat rechargeRatioPerShieldRatio)
        {
            this.data = data;
            this.shieldUsageRatio = shieldUsageRatio;
            this.baseRechargeRatioBoost = baseRechargeRatioBoost;
            rechargeRatioPerShield = rechargeRatioPerShieldRatio;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.ability = ability;
            this.source = source;
            this.controller = controller;

            ticker.RegisterActiveTickable(this);

            if (!source.TryGetComponent(out damageable)) return;

            for (int i = 0; i < data.AffectedAbilities.Count; i++)
            {
                controller.GetAbilityTypeSlot(data.AffectedAbilities[i]).RechargeSpeed.AddMultiplier(multiplier);
            }

            hasRequiredComponents = true;
        }

        public override bool CanActivate()
        {
            return hasRequiredComponents && damageable.TryGetLayer(data.ShieldType, out HealthLayer _);
        }

        public override void Activate(bool holding)
        {
            multiplier.UpdateMultiplier(1f);
            disableNextTick = false;

            currentTick = 0;
            timer = data.TickDuration;
        }

        public void UpdateActive()
        {
            if (!hasRequiredComponents) return;

            if (disableNextTick || !damageable.TryGetLayer(data.ShieldType, out HealthLayer shield))
            {
                ability.TryDeactivate();
                return;
            }
            else if (shield.Max.Value <= 0f)
            {
                ability.TryDeactivate();
                return;
            }

            timer += Time.deltaTime;

            if (timer >= data.TickDuration)
            {
                Tick(shield);
                timer = 0f;
                currentTick += 1;
            }
        }

        public override void Deactivate()
        {
            multiplier.UpdateMultiplier(1f);
        }

        public override void Destroy()
        {
            for (int i = 0; i < data.AffectedAbilities.Count; i++)
            {
                controller.GetAbilityTypeSlot(data.AffectedAbilities[i]).RechargeSpeed.RemoveMultiplier(multiplier);
            }
        }

        public override bool CanUpgrade() => true;

        public override void Upgrade(int levels)
        {
            baseRechargeRatioBoost.Upgrade(levels);
            shieldUsageRatio.Upgrade(levels);
            rechargeRatioPerShield.Upgrade(levels);
        }

        private void Tick(HealthLayer shield)
        {
            float currentShieldUsageRampUp = Mathf.Max(0f, currentTick - data.RampUpStartTick) * data.UsageRampUpRatio;
            float currentShieldUsageRatio = shieldUsageRatio.Value + currentShieldUsageRampUp;

            float targetShieldConsumption = shield.Max.Value * currentShieldUsageRatio;

            float shieldDamage = Mathf.Min(shield.Current, targetShieldConsumption);
            bool usedRemainingShield = Mathf.Approximately(shieldDamage, shield.Current);

            DamageInfo damageInfo = new DamageInfo(shieldDamage, data.Penetration, data.ProcCoefficient) { hit = false };
            damageable.DealDamage(damageInfo, new DamageableEventSource(source, source, Tag.None));

            float shieldConsumedRatio = shieldDamage / targetShieldConsumption;
            float consumptionRechargeBoost = shieldDamage * shieldConsumedRatio * rechargeRatioPerShield.Value;

            multiplier.UpdateMultiplier(1f + baseRechargeRatioBoost.Value + consumptionRechargeBoost);

            if (usedRemainingShield)
            {
                disableNextTick = true;
            }
        }
    }
}