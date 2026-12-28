using UnityEngine;
using Zeke.Collections;

namespace Zeke.DamageSystem
{
    public class DamageableEventListener : MonoBehaviour
    {
        public IOrderedActionSubscription<IPreDealDamageEvent> OnPreDealDamage => onPreDealDamage;
        public IOrderedActionSubscription<IPostDealDamageEvent> OnPostDealDamage => onPostDealDamage;

        public IOrderedActionSubscription<IKillEvent> OnKill => onKill;
        public IOrderedActionSubscription<IHitDamageEvent> OnHit => onHit;

        public IOrderedActionSubscription<IPreHealHealthEvent> OnPreHealHealth => onPreHealHealth;
        public IOrderedActionSubscription<IPostHealHealthEvent> OnPostHealHealth => onPostHealHealth;

        public IOrderedActionSubscription<IHitHealEvent> OnHealHit => onHealHit;

        private readonly OrderedAction<IPreDealDamageEvent> onPreDealDamage = new OrderedAction<IPreDealDamageEvent>();
        private readonly OrderedAction<IPostDealDamageEvent> onPostDealDamage = new OrderedAction<IPostDealDamageEvent>();

        private readonly OrderedAction<IKillEvent> onKill = new OrderedAction<IKillEvent>();
        private readonly OrderedAction<IHitDamageEvent> onHit = new OrderedAction<IHitDamageEvent>();

        private readonly OrderedAction<IPreHealHealthEvent> onPreHealHealth = new OrderedAction<IPreHealHealthEvent>();
        private readonly OrderedAction<IPostHealHealthEvent> onPostHealHealth = new OrderedAction<IPostHealHealthEvent>();

        private readonly OrderedAction<IHitHealEvent> onHealHit = new OrderedAction<IHitHealEvent>();

        internal void CallPreDealDamageEvent(IPreDealDamageEvent onPreDealDamageEvent) => onPreDealDamage.Invoke(onPreDealDamageEvent);
        internal void CallPostDealDamageEvent(IPostDealDamageEvent onPostDealDamageEvent) => onPostDealDamage.Invoke(onPostDealDamageEvent);

        internal void CallKillEvent(IKillEvent onKillEvent) => onKill.Invoke(onKillEvent);
        internal void CallHitEvent(IHitDamageEvent onHitEvent) => onHit.Invoke(onHitEvent);

        internal void CallPreHealHealthEvent(IPreHealHealthEvent onPreHealHealthEvent) => onPreHealHealth.Invoke(onPreHealHealthEvent);
        internal void CallPostHealHealthEvent(IPostHealHealthEvent onPostHealHealthEvent) => onPostHealHealth.Invoke(onPostHealHealthEvent);

        internal void CallHealHitEvent(IHitHealEvent onHealHitEvent) => onHealHit.Invoke(onHealHitEvent);
    }
}