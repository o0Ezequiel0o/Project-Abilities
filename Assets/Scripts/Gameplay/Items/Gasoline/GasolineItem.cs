using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.StatusEffects;
using Zeke.TeamSystem;

namespace Zeke.Items
{
    public class GasolineItem : Item
    {
        public override ItemData Data => data;
        private readonly GasolineItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private float Radius => data.Radius.GetValue(stacks);

        private readonly List<Collider2D> hits = new List<Collider2D>();
        
        private TeamManager teamManager;

        public GasolineItem(GasolineItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnKill.Subscribe(OnKill, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnKill.Unsubscribe(OnKill);
            }
        }

        private void OnKill(Damageable.IKillEvent damageEvent)
        {
            hits.Clear();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.HitLayers, useLayerMask = true };
            Physics2D.OverlapCircle(damageEvent.Receiver.transform.position, Radius, contactFilter, hits);

            for (int i = 0; i < hits.Count; i++)
            {
                if (hits[i].transform == source.transform) continue;
                if (teamManager.IsAlly(source, hits[i].gameObject)) continue;

                if (hits[i].TryGetComponent(out StatusEffectHandler statusEffectHandler))
                {
                    statusEffectHandler.ApplyEffect(data.StatusEffectToApply, source);
                }
            }
        }
    }
}