using UnityEngine;
using Zeke.Collections;

namespace Zeke.DamageSystem
{
    public class DamageableEventListener : MonoBehaviour
    {
        public IOrderedActionSubscription<IPreDamageEvent> OnPreDealDamage => onPreDealDamage;
        public IOrderedActionSubscription<IPostDamageEvent> OnPostDealDamage => onPostDealDamage;

        public IOrderedActionSubscription<IKillEvent> OnKill => onKill;
        public IOrderedActionSubscription<IHitDamageEvent> OnHit => onHit;

        public IOrderedActionSubscription<IPreHealEvent> OnPreHealHealth => onPreHealHealth;
        public IOrderedActionSubscription<IPostHealEvent> OnPostHealHealth => onPostHealHealth;

        public IOrderedActionSubscription<IHitHealEvent> OnHealHit => onHealHit;

        private readonly OrderedAction<IPreDamageEvent> onPreDealDamage = new OrderedAction<IPreDamageEvent>();
        private readonly OrderedAction<IPostDamageEvent> onPostDealDamage = new OrderedAction<IPostDamageEvent>();

        private readonly OrderedAction<IKillEvent> onKill = new OrderedAction<IKillEvent>();
        private readonly OrderedAction<IHitDamageEvent> onHit = new OrderedAction<IHitDamageEvent>();

        private readonly OrderedAction<IPreHealEvent> onPreHealHealth = new OrderedAction<IPreHealEvent>();
        private readonly OrderedAction<IPostHealEvent> onPostHealHealth = new OrderedAction<IPostHealEvent>();

        private readonly OrderedAction<IHitHealEvent> onHealHit = new OrderedAction<IHitHealEvent>();

        internal void CallPreDealDamageEvent(IPreDamageEvent onPreDealDamageEvent) => onPreDealDamage.Invoke(onPreDealDamageEvent);
        internal void CallPostDealDamageEvent(IPostDamageEvent onPostDealDamageEvent) => onPostDealDamage.Invoke(onPostDealDamageEvent);

        internal void CallKillEvent(IKillEvent onKillEvent) => onKill.Invoke(onKillEvent);
        internal void CallHitEvent(IHitDamageEvent onHitEvent) => onHit.Invoke(onHitEvent);

        internal void CallPreHealHealthEvent(IPreHealEvent onPreHealHealthEvent) => onPreHealHealth.Invoke(onPreHealHealthEvent);
        internal void CallPostHealHealthEvent(IPostHealEvent onPostHealHealthEvent) => onPostHealHealth.Invoke(onPostHealHealthEvent);

        internal void CallHealHitEvent(IHitHealEvent onHealHitEvent) => onHealHit.Invoke(onHealHitEvent);
    }
}