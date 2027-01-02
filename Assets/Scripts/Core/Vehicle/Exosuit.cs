using UnityEngine;
using Zeke.DamageSystem;
using Zeke.StatusEffects;

public class Exosuit : Vehicle
{
    [Header("Dependency")]
    [SerializeField] private Damageable damageable;
    [SerializeField] private StatusEffectHandler statusEffectHandler;

    private readonly StatusEffectHandler.ImmunitySourceID statusImmunityID = new StatusEffectHandler.ImmunitySourceID();
    private readonly Damageable.ImmunitySourceID damageImmunityID = new Damageable.ImmunitySourceID();

    protected override void OnEnterVehicle(GameObject source)
    {
        SubscribeToEvents(source);
    }

    protected override void OnExitVehicle(GameObject source)
    {
        UnsubscribeFromEvents(source);
    }

    private void Reset()
    {
        damageable = GetComponentInChildren<Damageable>();
        statusEffectHandler = GetComponentInChildren<StatusEffectHandler>();
    }

    private void SubscribeToEvents(GameObject source)
    {
        if (source.TryGetComponent(out Damageable damageable))
        {
            damageable.AddImmunitySource(damageImmunityID);
            damageable.onDamageEvent.Subscribe(RedirectDamage);
        }
        if (source.TryGetComponent(out StatusEffectHandler statusEffectHandler))
        {
            statusEffectHandler.AddImmunitySource(statusImmunityID);
            statusEffectHandler.onStatusEffect.Subscribe(RedirectStatusEffect);
        }
    }

    private void UnsubscribeFromEvents(GameObject source)
    {
        if (source.TryGetComponent(out Damageable damageable))
        {
            damageable.RemoveImmunitySource(damageImmunityID);
            damageable.onDamageEvent.Subscribe(RedirectDamage);
        }
        if (source.TryGetComponent(out StatusEffectHandler statusEffectHandler))
        {
            statusEffectHandler.RemoveImmunitySource(statusImmunityID);
            statusEffectHandler.onStatusEffect.Unsubscribe(RedirectStatusEffect);
        }
    }

    private void RedirectDamage(IDamageEvent damageEvent)
    {
        if (damageable == null) return;

        DamageInfo damageInfo = new DamageInfo(damageEvent.BaseDamage, damageEvent.ArmorPenetration, damageEvent.ProcCoefficient);
        damageable.DealDamage(damageInfo, damageEvent.Source, damageEvent.ProcChainBranch);
    }

    private void RedirectStatusEffect(StatusEffectHandler.EffectApplyInfo effectInfo)
    {
        if (statusEffectHandler == null || effectInfo.data.AlwaysApply) return;
        statusEffectHandler.ApplyEffect(effectInfo.data, effectInfo.source, effectInfo.stacks);
    }

    private class RedirectedHitData
    {
        public Damageable receiver;
        public GameObject sourceUser;
        public GameObject sourceObject;
    }
}