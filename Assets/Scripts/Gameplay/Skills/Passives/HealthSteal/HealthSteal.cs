using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

public class HealthSteal : PassiveBase
{
    public override PassiveData Data => data;
    private readonly HealthStealData data;

    private readonly GameObject source;

    private Damageable damageable;
    private DamageableEventListener damageableEventListener;

    private bool hasComponents = false;

    private readonly Stat stealRatio;

    public HealthSteal(GameObject source, PassiveController passiveController, HealthStealData data, Stat stealRatio) : base(passiveController)
    {
        this.source = source;
        this.data = data;

        this.stealRatio = stealRatio;
    }

    public override void Awake()
    {
        if (!source.TryGetComponent(out damageableEventListener)) return;
        if (!source.TryGetComponent(out damageable)) return;

        damageableEventListener.OnPostDealDamage.Subscribe(OnPostDealDamage);

        hasComponents = true;
    }

    public override void OnRemove()
    {
        if (hasComponents)
        {
            damageableEventListener.OnPostDealDamage.Unsubscribe(OnPostDealDamage);
        }
    }

    protected override void OnUpgrade(int levels)
    {
        stealRatio.Upgrade(levels);
    }

    private void OnPostDealDamage(IPostDealDamageEvent damageEvent)
    {
        if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;

        float layerDamage = damageEvent.GetDamageDealt(data.TargetLayer);

        if (layerDamage > 0f)
        {
            float healing = Mathf.Min(damageEvent.BaseDamage, layerDamage * stealRatio.Value);
            HealInfo info = new HealInfo(healing, data.ProcCoefficient, data.TargetLayer);
            damageable.GiveHealing(info, new DamageableEventSource(source, data.Tags));
        }
    }
}