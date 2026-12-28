using UnityEngine;
using Zeke.DamageSystem;

public class HealthSteal : PassiveBase
{
    public override PassiveData Data => data;
    private readonly HealthStealData data;

    private readonly GameObject source;

    private Damageable damageable;
    private DamageableEventListener damageableEventListener;

    private bool hasComponents = false;

    public HealthSteal(GameObject source, PassiveController passiveController, HealthStealData data) : base(passiveController)
    {
        this.source = source;
        this.data = data;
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

    protected override void UpgradeInternal(int levels) { }

    private void OnPostDealDamage(IPostDealDamageEvent damageEvent)
    {
        if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;

        float layerDamage = damageEvent.GetDamageDealt(data.TargetLayer);

        if (layerDamage > 0f)
        {
            float healing = layerDamage * data.StealRatio.GetValue(Level);
            HealInfo info = new HealInfo(healing, data.ProcCoefficient, data.TargetLayer);
            damageable.GiveHealing(info, new DamageableEventSource(source, data.Tags));
        }
    }
}