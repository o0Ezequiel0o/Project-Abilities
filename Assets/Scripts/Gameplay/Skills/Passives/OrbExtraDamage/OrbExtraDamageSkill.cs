using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

public class OrbExtraDamageSkill : PassiveBase
{
    public override PassiveData Data => data;
    private readonly OrbExtraDamageSkillData data;

    private readonly GameObject source;

    private readonly Stat extraDamage;

    public OrbExtraDamageSkill(GameObject source, PassiveController passiveController, OrbExtraDamageSkillData data, Stat extraDamage) : base(passiveController)
    {
        this.source = source;
        this.data = data;

        this.extraDamage = extraDamage;
    }

    public override void Awake()
    {
        if (source.TryGetComponent(out DamageableEventListener eventListener))
        {
            eventListener.OnPostDealDamage.Subscribe(OnPostDealDamage);
        }
    }

    public override void OnRemove()
    {
        if (source.TryGetComponent(out DamageableEventListener eventListener))
        {
            eventListener.OnPostDealDamage.Unsubscribe(OnPostDealDamage);
        }
    }

    protected override void UpgradeInternal(int levels)
    {
        extraDamage.Upgrade(levels);
    }

    private void OnPostDealDamage(IPostDealDamageEvent damageEvent)
    {
        if (damageEvent.Source.cause == null) return;

        if (damageEvent.Source.HasTag(data.OrbTag))
        {
            DamageInfo damageInfo = new DamageInfo(extraDamage.Value, data.ArmorPenetration, data.ProcCoefficient)
            {
                hit = false
            };

            damageEvent.Receiver.DealDamage(damageInfo, new DamageableEventSource(source, source, Tag.None));
        }
    }
}