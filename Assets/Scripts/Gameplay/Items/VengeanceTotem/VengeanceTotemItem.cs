using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Tags;

namespace Zeke.Items
{
    public class VengeanceTotemItem : Item
    {
        public override ItemData Data => data;
        private readonly VengeanceTotemItemData data;

        private readonly GameObject source;

        public VengeanceTotemItem(VengeanceTotemItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onPostTakeDamage.Subscribe(OnTakenDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onPostTakeDamage.Unsubscribe(OnTakenDamage);
            }
        }

        private void OnTakenDamage(IPostDealDamageEvent damageEvent)
        {
            if (damageEvent.Source.dealer == null || damageEvent.Source.dealer == source) return;
            if (InProcChain(damageEvent.ProcChainBranch)) return;

            if (damageEvent.Source.dealer.TryGetComponent(out Damageable damageable))
            {
                List<IProcSource> newProcChainBranch = new List<IProcSource>(damageEvent.ProcChainBranch) { Data };

                DamageInfo damageInfo = new DamageInfo(data.Damage.GetValue(stacks), data.ProcCoefficient, data.ArmorPenetration)
                {
                    direction = (damageEvent.Source.dealer.transform.position - source.transform.position).normalized,
                    hit = false
                };

                damageable.DealDamage(damageInfo, new DamageableEventSource(source, source, Tag.None), newProcChainBranch);
            }
        }
    }
}