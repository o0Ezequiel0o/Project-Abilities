using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;
using Zeke.TeamSystem;

namespace Zeke.Abilities.Modules
{
    public class AreaDamage : AbilityModule
    {
        private readonly AreaDamageData data;

        private readonly Stat radius;
        private readonly Stat damage;

        private GameObject source;

        private readonly List<Collider2D> hits = new List<Collider2D>();
        
        private TeamManager teamManager;

        public AreaDamage(AreaDamageData data, Stat radius, Stat damage)
        {
            this.data = data;
            this.radius = radius;
            this.damage = damage;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.source = source;
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            hits.Clear();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.HitLayers, useLayerMask = true };
            Physics2D.OverlapCircle(source.transform.position, radius.Value, contactFilter, hits);

            for (int i = 0; i < hits.Count; i++)
            {
                bool damageRejected = false;

                if (hits[i].gameObject == source) continue;

                if (teamManager.IsAlly(hits[i].gameObject, source)) continue;

                if (hits[i].TryGetComponent(out Damageable damageable))
                {
                    DamageInfo info = new DamageInfo(damage.Value, data.ArmorPenetration, data.ProcCoefficient);
                    damageRejected = damageable.DealDamage(info, new DamageableEventSource(source, source, Tag.None)).IsRejected;
                }

                if (damageRejected) continue;

                Vector3 knockBackDirection = (hits[i].transform.position - source.transform.position).normalized;

                if (hits[i].TryGetComponent(out Physics physics))
                {
                    physics.AddForce(data.Knockback * knockBackDirection);
                }
            }
        }

        public override void Upgrade(int levels)
        {
            radius.Upgrade(levels);
            damage.Upgrade(levels);
        }
    }
}