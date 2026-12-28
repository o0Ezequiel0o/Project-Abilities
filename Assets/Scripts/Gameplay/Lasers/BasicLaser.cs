using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using VContainer;
using Zeke.Tags;

public class FireBasicLaser : Laser
{
    private TeamManager teamManager;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    protected override bool OnCollision(GameObject hit, bool tipHit)
    {
        if (teamManager.IsAlly(source, hit)) return false;

        if (hit.TryGetComponent(out Damageable damageable))
        {
            float calculatedDamage = !tipHit ? damage : damage * tipDamageMultiplier;

            DamageInfo damageInfo = new DamageInfo(calculatedDamage, armorPenetration, procCoefficient)
            {
                direction = (hit.transform.position - source.transform.position).normalized
            };

            damageable.DealDamage(damageInfo, new DamageableEventSource(source, gameObject, Tag.None));
            return true;
        }

        return false;
    }
}