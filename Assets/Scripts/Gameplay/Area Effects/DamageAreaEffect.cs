using System.Collections.Generic;
using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using VContainer;
using Zeke.Tags;

public class DamageAreaEffect : AreaEffect
{
    protected float damage = 0f;
    protected float armorPenetration = 0f;
    protected float procCoefficient = 0f;

    protected GameObject source;
    protected Teams team;

    private TeamManager teamManager;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    public void CreateAreaEffect(int ticks, float tickInterval, float radius, DamageData damageData, GameObject source, Teams team)
    {
        damage = damageData.damage;
        armorPenetration = damageData.armorPenetration;
        procCoefficient = damageData.procCoefficient;

        this.source = source;
        this.team = team;

        CreateAreaEffectBase(ticks, tickInterval, radius);
    }

    protected override void OnTick(List<Collider2D> hits, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject receiver = hits[i].gameObject;

            if (receiver == source) continue;
            if (teamManager.IsAlly(source, receiver)) continue;

            if (receiver.TryGetComponent(out Damageable damageable))
            {
                DamageInfo damageInfo = new DamageInfo(damage, armorPenetration, procCoefficient)
                {
                    hit = false,
                };

                damageable.DealDamage(damageInfo, new DamageableEventSource(source, gameObject, Tag.None));
            }
        }
    }
}