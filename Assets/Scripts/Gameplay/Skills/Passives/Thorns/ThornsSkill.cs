using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

using static Zeke.DamageSystem.Damageable;

public class ThornsSkill : PassiveBase
{
    public override PassiveData Data => data;
    private readonly ThornsSkillData data;

    private readonly GameObject source;

    private readonly Stat damagePerArmor;

    public ThornsSkill(GameObject source, PassiveController passiveController, ThornsSkillData data, Stat damagePerArmor) : base(passiveController)
    {
        this.source = source;
        this.data = data;

        this.damagePerArmor = damagePerArmor;
    }

    public override void Awake()
    {
        if (source.TryGetComponent(out Damageable damageable))
        {
            damageable.onPostTakeDamage.Subscribe(OnTakenDamage);
        }
    }

    public override void OnRemove()
    {
        if (source.TryGetComponent(out Damageable damageable))
        {
            damageable.onPostTakeDamage.Unsubscribe(OnTakenDamage);
        }
    }

    protected override void UpgradeInternal(int levels)
    {
        damagePerArmor.Upgrade(levels);
    }

    private void OnTakenDamage(IDealtDamageEvent damageEvent)
    {
        if (damageEvent.Source.dealer == null || damageEvent.Source.dealer == source) return;

        if ((damageEvent.Source.dealer.transform.position - source.transform.position).sqrMagnitude > data.MaxRange * data.MaxRange) return;

        float damage = damageEvent.Receiver.Armor.Value * damagePerArmor.Value * CalculateDamageReduction(damageEvent.Receiver.Armor.Value);

        if (damageEvent.Source.dealer.TryGetComponent(out Damageable damageable))
        {
            DamageInfo damageInfo = new DamageInfo(damage, data.ArmorPenetration, data.ProcCoefficient)
            {
                direction = (damageEvent.Source.dealer.transform.position - source.transform.position).normalized
            };

            damageable.DealDamage(damageInfo, new DamageableEventSource(source, source));
        }
    }
}