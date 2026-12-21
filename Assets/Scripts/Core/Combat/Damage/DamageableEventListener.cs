using UnityEngine;
using Zeke.Collections;

namespace Zeke.DamageSystem
{
    public class DamageableEventListener : MonoBehaviour
    {
        public IOrderedActionSubscription<IDealDamageEvent> OnPreDealDamage => onPreDealDamage;
        public IOrderedActionSubscription<IDealtDamageEvent> OnPostDealDamage => onPostDealDamage;

        public IOrderedActionSubscription<IKillEvent> OnKill => onKill;
        public IOrderedActionSubscription<IHitDamageEvent> OnHit => onHit;

        public IOrderedActionSubscription<IHealHealthEvent> OnPreHealHealth => onPreHealHealth;
        public IOrderedActionSubscription<IHealedHealthEvent> OnPostHealHealth => onPostHealHealth;

        public IOrderedActionSubscription<IHitHealEvent> OnHealHit => onHealHit;

        private readonly OrderedAction<IDealDamageEvent> onPreDealDamage = new OrderedAction<IDealDamageEvent>();
        private readonly OrderedAction<IDealtDamageEvent> onPostDealDamage = new OrderedAction<IDealtDamageEvent>();

        private readonly OrderedAction<IKillEvent> onKill = new OrderedAction<IKillEvent>();
        private readonly OrderedAction<IHitDamageEvent> onHit = new OrderedAction<IHitDamageEvent>();

        private readonly OrderedAction<IHealHealthEvent> onPreHealHealth = new OrderedAction<IHealHealthEvent>();
        private readonly OrderedAction<IHealedHealthEvent> onPostHealHealth = new OrderedAction<IHealedHealthEvent>();

        private readonly OrderedAction<IHitHealEvent> onHealHit = new OrderedAction<IHitHealEvent>();

        internal void CallPreDealDamageEvent(IDealDamageEvent onPreDealDamageEvent) => onPreDealDamage.Invoke(onPreDealDamageEvent);
        internal void CallPostDealDamageEvent(IDealtDamageEvent onPostDealDamageEvent) => onPostDealDamage.Invoke(onPostDealDamageEvent);

        internal void CallKillEvent(IKillEvent onKillEvent) => onKill.Invoke(onKillEvent);
        internal void CallHitEvent(IHitDamageEvent onHitEvent) => onHit.Invoke(onHitEvent);

        internal void CallPreHealHealthEvent(IHealHealthEvent onPreHealHealthEvent) => onPreHealHealth.Invoke(onPreHealHealthEvent);
        internal void CallPostHealHealthEvent(IHealedHealthEvent onPostHealHealthEvent) => onPostHealHealth.Invoke(onPostHealHealthEvent);

        internal void CallHealHitEvent(IHitHealEvent onHealHitEvent) => onHealHit.Invoke(onHealHitEvent);
    }
}