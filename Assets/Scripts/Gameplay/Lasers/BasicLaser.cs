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

    protected override void OnCollision(GameObject hit)
    {
        if (teamManager.IsAlly(source, hit)) return;

        if (hit.TryGetComponent(out Damageable damageable))
        {
            DamageInfo damageInfo = new DamageInfo(damage, armorPenetration, procCoefficient)
            {
                direction = (hit.transform.position - source.transform.position).normalized
            };

            damageable.DealDamage(damageInfo, source, gameObject);
        }
    }
}