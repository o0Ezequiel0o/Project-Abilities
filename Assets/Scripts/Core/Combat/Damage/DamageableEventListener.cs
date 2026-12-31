using UnityEngine;
using Zeke.Collections;

namespace Zeke.DamageSystem
{
    public class DamageableEventListener : MonoBehaviour
    {
        public IOrderedActionSubscription<IPreDamageEvent> OnPreDamage => onPreDamage;
        public IOrderedActionSubscription<IPostDamageEvent> OnPostDamage => onPostDamage;

        public IOrderedActionSubscription<IKillEvent> OnKill => onKill;
        public IOrderedActionSubscription<IHitDamageEvent> OnHit => onHit;

        public IOrderedActionSubscription<IPreHealEvent> OnPreHeal => onPreHeal;
        public IOrderedActionSubscription<IPostHealEvent> OnPostHeal => onPostHeal;

        public IOrderedActionSubscription<IHitHealEvent> OnHealHit => onHealHit;

        private readonly OrderedAction<IPreDamageEvent> onPreDamage = new OrderedAction<IPreDamageEvent>();
        private readonly OrderedAction<IPostDamageEvent> onPostDamage = new OrderedAction<IPostDamageEvent>();

        private readonly OrderedAction<IKillEvent> onKill = new OrderedAction<IKillEvent>();
        private readonly OrderedAction<IHitDamageEvent> onHit = new OrderedAction<IHitDamageEvent>();

        private readonly OrderedAction<IPreHealEvent> onPreHeal = new OrderedAction<IPreHealEvent>();
        private readonly OrderedAction<IPostHealEvent> onPostHeal = new OrderedAction<IPostHealEvent>();

        private readonly OrderedAction<IHitHealEvent> onHealHit = new OrderedAction<IHitHealEvent>();

        internal void CallPreDamageEvent(IPreDamageEvent onPreDealDamageEvent) => onPreDamage.Invoke(onPreDealDamageEvent);
        internal void CallPostDamageEvent(IPostDamageEvent onPostDealDamageEvent) => onPostDamage.Invoke(onPostDealDamageEvent);

        internal void CallKillEvent(IKillEvent onKillEvent) => onKill.Invoke(onKillEvent);
        internal void CallHitEvent(IHitDamageEvent onHitEvent) => onHit.Invoke(onHitEvent);

        internal void CallPreHealEvent(IPreHealEvent onPreHealHealthEvent) => onPreHeal.Invoke(onPreHealHealthEvent);
        internal void CallPostHealEvent(IPostHealEvent onPostHealHealthEvent) => onPostHeal.Invoke(onPostHealHealthEvent);

        internal void CallHealHitEvent(IHitHealEvent onHealHitEvent) => onHealHit.Invoke(onHealHitEvent);
    }
}