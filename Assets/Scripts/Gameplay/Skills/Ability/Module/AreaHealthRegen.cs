using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;
using Zeke.TeamSystem;

namespace Zeke.Abilities.Modules
{
    public class AreaHealthRegen : HealthRegen
    {
        private readonly AreaHealthRegenData data;

        private readonly Stat radius;

        private readonly List<Collider2D> hits = new List<Collider2D>();
        
        private TeamManager teamManager;

        public AreaHealthRegen(AreaHealthRegenData data, Stat amount, Stat interval, Stat radius) : base(data, amount, interval)
        {
            this.data = data;
            this.radius = radius;
        } 

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void OnHealthRegenTick()
        {
            base.OnHealthRegenTick();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.HitLayers, useLayerMask = true };
            int hitsCount = Physics2D.OverlapCircle(source.transform.position, radius.Value, contactFilter, hits);

            for (int i = 0; i < hitsCount; i++)
            {
                if (teamManager.IsEnemy(source, hits[i].gameObject)) continue;

                if (hits[i].TryGetComponent(out Damageable damageable))
                {
                    HealInfo heal = new HealInfo(amount.Value, data.ProcCoefficient, data.HealthType);
                    damageable.GiveHealing(heal, new DamageableEventSource(source, source, Tag.None));
                }
            }
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            radius.Upgrade(levels);
        }
    }
}