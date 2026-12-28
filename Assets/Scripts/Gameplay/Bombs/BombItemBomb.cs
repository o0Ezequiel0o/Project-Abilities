using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using VContainer;
using Zeke.Tags;

public class BombItemBomb : Bomb
{
    private TeamManager teamManager;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    public void StartFuse(float duration, float radius, DamageData damageData, float knockback, GameObject source, Teams team)
    {
        StartFuseBase(duration, radius, damageData, knockback, source, team);
    }

    protected override void Hit(Collider2D hit)
    {
        if (teamManager.IsAlly(team, hit.gameObject)) return;

        bool damageRejected = false;

        Vector2 direction = (hit.transform.position - transform.position).normalized;

        if (hit.gameObject.TryGetComponent(out Damageable damageable))
        {
            DamageInfo damageInfo = new DamageInfo(damage, armorPenetration, procCoefficient)
            {
                direction = direction,
                hit = true
            };

            damageRejected = damageable.DealDamage(damageInfo, new DamageableEventSource(source, gameObject, Tag.None)).IsRejected;
        }

        if (!damageRejected)
        {
            ApplyKnockback(hit.gameObject, direction);
        }
    }
}