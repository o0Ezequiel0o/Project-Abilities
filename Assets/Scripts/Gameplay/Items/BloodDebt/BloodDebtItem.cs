using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;

using static Zeke.DamageSystem.Damageable;

namespace Zeke.Items
{
    public class BloodDebtItem : Item
    {
        public override ItemData Data => data;
        private readonly BloodDebtItemData data;

        private readonly GameObject source;

        private Damageable damageable;

        public BloodDebtItem(BloodDebtItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out damageable))
            {
                damageable.onPostTakeDamage.Subscribe(OnTakenDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out damageable))
            {
                damageable.onPostTakeDamage.Unsubscribe(OnTakenDamage);
            }
        }

        private void OnTakenDamage(IDealtDamageEvent damageEvent)
        {
            if (damageEvent.Source.dealer != null && damageEvent.Source.dealer == source) return;
            if (InProcChain(damageEvent.ProcChainBranch)) return;

            List<IProcSource> newProcChainBranch = new List<IProcSource>(damageEvent.ProcChainBranch) { Data };
            HealInfo heal = new HealInfo(data.Healing.GetValue(stacks), data.ProcCoefficient, data.HealthType);
            damageable.GiveHealing(heal, new DamageableEventSource(source, source), newProcChainBranch);
        }
    }
}