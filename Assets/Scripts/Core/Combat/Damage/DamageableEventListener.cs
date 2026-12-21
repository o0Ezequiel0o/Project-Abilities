using UnityEngine;
using Zeke.Collections;

namespace Zeke.DamageSystem
{
    public class DamageableEventListener : MonoBehaviour
    {
        public IOrderedActionSubscription<IDealDamageEvent> OnDealDamage => onDealDamage;
        public IOrderedActionSubscription<IDealtDamageEvent> OnDealtDamage => onDealtDamage;

        public IOrderedActionSubscription<IKillEvent> OnKill => onKill;
        public IOrderedActionSubscription<IHitDamageEvent> OnHit => onHit;

        public IOrderedActionSubscription<IHealHealthEvent> OnHealHealth => onHealHealth;
        public IOrderedActionSubscription<IHealedHealthEvent> OnHealedHealth => onHealedHealth;

        public IOrderedActionSubscription<IHitHealEvent> OnHealHit => onHealHit;

        private readonly OrderedAction<IDealDamageEvent> onDealDamage = new OrderedAction<IDealDamageEvent>();
        private readonly OrderedAction<IDealtDamageEvent> onDealtDamage = new OrderedAction<IDealtDamageEvent>();

        private readonly OrderedAction<IKillEvent> onKill = new OrderedAction<IKillEvent>();
        private readonly OrderedAction<IHitDamageEvent> onHit = new OrderedAction<IHitDamageEvent>();

        private readonly OrderedAction<IHealHealthEvent> onHealHealth = new OrderedAction<IHealHealthEvent>();
        private readonly OrderedAction<IHealedHealthEvent> onHealedHealth = new OrderedAction<IHealedHealthEvent>();

        private readonly OrderedAction<IHitHealEvent> onHealHit = new OrderedAction<IHitHealEvent>();

        internal void CallDealDamageEvent(IDealDamageEvent onDealDamageEvent) => onDealDamage.Invoke(onDealDamageEvent);
        internal void CallDealtDamageEvent(IDealtDamageEvent onDealtDamageEvent) => onDealtDamage.Invoke(onDealtDamageEvent);

        internal void CallKillEvent(IKillEvent onKillEvent) => onKill.Invoke(onKillEvent);
        internal void CallHitEvent(IHitDamageEvent onHitEvent) => onHit.Invoke(onHitEvent);

        internal void CallHealHealthEvent(IHealHealthEvent onHealHealthEvent) => onHealHealth.Invoke(onHealHealthEvent);
        internal void CallHealedHealthEvent(IHealedHealthEvent onHealedHealthEvent) => onHealedHealth.Invoke(onHealedHealthEvent);

        internal void CallHealHitEvent(IHitHealEvent onHealHitEvent) => onHealHit.Invoke(onHealHitEvent);
    }
}