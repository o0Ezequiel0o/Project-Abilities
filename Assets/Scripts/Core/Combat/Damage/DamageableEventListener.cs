using UnityEngine;
using Zeke.Collections;

namespace Zeke.DamageSystem
{
    public class DamageableEventListener : MonoBehaviour
    {
        [AllowTransient] public IOrderedActionSubscription<IPreDamageEvent> OnPreDamage => onPreDamage;
        [AllowTransient] public IOrderedActionSubscription<IPostDamageEvent> OnPostDamage => onPostDamage;

        [AllowTransient] public IOrderedActionSubscription<IKillEvent> OnKill => onKill;
        [AllowTransient] public IOrderedActionSubscription<IHitDamageEvent> OnHit => onHit;

        [AllowTransient] public IOrderedActionSubscription<IPreHealEvent> OnPreHeal => onPreHeal;
        [AllowTransient] public IOrderedActionSubscription<IPostHealEvent> OnPostHeal => onPostHeal;

        [AllowTransient] public IOrderedActionSubscription<IHitHealEvent> OnHealHit => onHealHit;

        [AllowTransient] private readonly OrderedAction<IPreDamageEvent> onPreDamage = new OrderedAction<IPreDamageEvent>();
        [AllowTransient] private readonly OrderedAction<IPostDamageEvent> onPostDamage = new OrderedAction<IPostDamageEvent>();

        [AllowTransient] private readonly OrderedAction<IKillEvent> onKill = new OrderedAction<IKillEvent>();
        [AllowTransient] private readonly OrderedAction<IHitDamageEvent> onHit = new OrderedAction<IHitDamageEvent>();

        [AllowTransient] private readonly OrderedAction<IPreHealEvent> onPreHeal = new OrderedAction<IPreHealEvent>();
        [AllowTransient] private readonly OrderedAction<IPostHealEvent> onPostHeal = new OrderedAction<IPostHealEvent>();

        [AllowTransient] private readonly OrderedAction<IHitHealEvent> onHealHit = new OrderedAction<IHitHealEvent>();

        internal void CallPreDamageEvent(IPreDamageEvent onPreDealDamageEvent) => onPreDamage.Invoke(onPreDealDamageEvent);
        internal void CallPostDamageEvent(IPostDamageEvent onPostDealDamageEvent) => onPostDamage.Invoke(onPostDealDamageEvent);

        internal void CallKillEvent(IKillEvent onKillEvent) => onKill.Invoke(onKillEvent);
        internal void CallHitEvent(IHitDamageEvent onHitEvent) => onHit.Invoke(onHitEvent);

        internal void CallPreHealEvent(IPreHealEvent onPreHealHealthEvent) => onPreHeal.Invoke(onPreHealHealthEvent);
        internal void CallPostHealEvent(IPostHealEvent onPostHealHealthEvent) => onPostHeal.Invoke(onPostHealHealthEvent);

        internal void CallHealHitEvent(IHitHealEvent onHealHitEvent) => onHealHit.Invoke(onHealHitEvent);
    }
}