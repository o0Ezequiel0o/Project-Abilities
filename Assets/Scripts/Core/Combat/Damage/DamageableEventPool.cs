using System.Collections.Generic;
using UnityEngine;

namespace Zeke.DamageSystem
{
    public class DamageableEventPool : MonoBehaviour
    {
        private readonly Stack<DamageEvent> damageEvents = new Stack<DamageEvent>();
        private readonly Stack<HealEvent> healEvents = new Stack<HealEvent>();

        public DamageEvent GetDamage(DamageInfo damageInfo, Damageable receiver, DamageableEventSource source, IReadOnlyList<IProcSource> procChain)
        {
            if (damageEvents.Count == 0)
            {
                return new DamageEvent(this).Initialize(damageInfo, receiver, source, procChain);
            }

            return damageEvents.Pop().Initialize(damageInfo, receiver, source, procChain);
        }

        public void ReturnDamage(DamageEvent damageEvent)
        {
            damageEvents.Push(damageEvent);
        }

        public HealEvent GetHeal(HealInfo healInfo, Damageable receiver, DamageableEventSource source, List<IProcSource> procChain)
        {
            if (healEvents.Count == 0)
            {
                return new HealEvent(this).Initialize(healInfo, receiver, source, procChain);
            }

            return healEvents.Pop().Initialize(healInfo, receiver, source, procChain);
        }

        public void ReturnHeal(HealEvent healEvent)
        {
            healEvents.Push(healEvent);
        }
    }
}