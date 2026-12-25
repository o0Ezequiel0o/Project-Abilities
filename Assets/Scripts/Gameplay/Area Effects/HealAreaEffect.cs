using System.Collections.Generic;
using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using VContainer;

public class HealAreaEffect : AreaEffect
{
    [SerializeField] private HealthType healthType;

    protected float healing = 0f;
    protected float procCoefficient = 0f;

    protected GameObject source;
    protected Teams team;

    private TeamManager teamManager;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    public void CreateAreaEffect(int ticks, float tickInterval, float radius, HealData healData, GameObject source, Teams team)
    {
        healing = healData.healing;
        procCoefficient = healData.procCoefficient;

        this.source = source;
        this.team = team;

        CreateAreaEffect(ticks, tickInterval, radius);
        transform.localScale = 2f * radius * Vector3.one;
    }

    protected override void OnTick(List<Collider2D> hits, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject receiver = hits[i].gameObject;

            if (receiver == source) continue;
            if (teamManager.IsEnemy(source, receiver)) continue;

            if (receiver.TryGetComponent(out Damageable damageable))
            {
                HealInfo heal = new HealInfo(healing, procCoefficient, healthType);
                damageable.GiveHealing(heal, new DamageableEventSource(source, gameObject));
            }
        }
    }
}