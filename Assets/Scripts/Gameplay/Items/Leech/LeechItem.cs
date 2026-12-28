using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Tags;

namespace Zeke.Items
{
    public class LeechItem : Item
    {
        public override ItemData Data => data;
        private readonly LeechItemData data;

        private readonly GameObject source;

        private Damageable damageable;

        private bool hasRequiredComponents = false;

        public LeechItem(LeechItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnPostDealDamage.Subscribe(OnPostDealDamage, data.ProcPriority);
            }

            hasRequiredComponents = source.TryGetComponent(out damageable);
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnPostDealDamage.Unsubscribe(OnPostDealDamage);
            }
        }

        private void OnPostDealDamage(IPostDealDamageEvent damageEvent)
        {
            if (!hasRequiredComponents) return;

            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;
            if (InProcChain(damageEvent.ProcChainBranch)) return;

            List<IProcSource> newProcChainBranch = new List<IProcSource>(damageEvent.ProcChainBranch) { Data };
            float healing = damageEvent.Damage * data.DamageHealRatio.GetValue(stacks);

            HealInfo heal = new HealInfo(healing, data.ProcCoefficient, data.HealthType);
            damageable.GiveHealing(heal, new DamageableEventSource(source, source, Tag.None), newProcChainBranch);
        }
    }
}