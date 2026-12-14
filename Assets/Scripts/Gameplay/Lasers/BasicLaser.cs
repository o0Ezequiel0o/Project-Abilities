using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using VContainer;

public class FireBasicLaser : Laser
{
    private TeamManager teamManager;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    protected override bool OnCollision(GameObject hit)
    {
        if (teamManager.IsAlly(source, hit)) return false;

        if (hit.TryGetComponent(out Damageable damageable))
        {
            DamageInfo damageInfo = new DamageInfo(damage, armorPenetration, procCoefficient)
            {
                direction = (hit.transform.position - source.transform.position).normalized
            };

            damageable.DealDamage(damageInfo, source, gameObject);
            return true;
        }

        return false;
    }
}