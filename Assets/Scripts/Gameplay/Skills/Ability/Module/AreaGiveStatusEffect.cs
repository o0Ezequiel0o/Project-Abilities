using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Stats;
using Zeke.StatusEffects;
using Zeke.TeamSystem;

namespace Zeke.Abilities.Modules
{
    public class AreaGiveStatusEffect : GiveStatusEffect
    {
        private readonly AreaGiveStatusEffectData data;

        private readonly Stat radius;

        private readonly List<Collider2D> hits = new List<Collider2D>();
        
        private TeamManager teamManager;

        public AreaGiveStatusEffect(AreaGiveStatusEffectData data, Stat stacks, Stat radius) : base(data, stacks)
        {
            this.data = data;
            this.radius = radius;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            if (data.Targeting == TargetingType.Allies)
            {
                base.Activate(holding);
            }

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.HitLayers, useLayerMask = true };
            int hitsCount = Physics2D.OverlapCircle(source.transform.position, radius.Value, contactFilter, hits);

            for (int i = 0; i < hitsCount; i++)
            {
                if (data.Targeting == TargetingType.Allies)
                {
                    if (teamManager.IsEnemy(source, hits[i].gameObject)) continue;
                }
                else if (data.Targeting == TargetingType.Enemies)
                {
                    if (teamManager.IsAlly(source, hits[i].gameObject)) continue;
                }

                if (hits[i].TryGetComponent(out StatusEffectHandler statusEffectHandler))
                {
                    statusEffectHandler.ApplyEffect(data.StatusEffect, source, stacks.ValueInt);
                }
            }
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            radius.Upgrade(levels);
        }

        public enum TargetingType
        {
            Enemies,
            Allies
        }
    }
}