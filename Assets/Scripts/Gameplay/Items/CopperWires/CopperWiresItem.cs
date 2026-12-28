using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Tags;
using Zeke.TeamSystem;

namespace Zeke.Items
{
    public class CopperWiresItem : Item
    {
        public override ItemData Data => data;
        private readonly CopperWiresItemData data;

        private readonly GameObject source;

        private readonly List<Collider2D> hits = new List<Collider2D>();
        private readonly List<Transform> procTargets = new List<Transform>();

        private Predicate<GameObject> targetFilter = null;
        
        private TeamManager teamManager;
        private ItemHandler itemHandler;

        public CopperWiresItem(CopperWiresItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void Initialize()
        {
            targetFilter = CanTarget;

            itemHandler = source.GetComponent<ItemHandler>();

            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnHit.Subscribe(OnHit, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnHit.Unsubscribe(OnHit);
            }
        }
        
        private void OnHit(IHitDamageEvent damageEvent)
        {
            if (!RollProc(data.ProcChance, damageEvent.ProcCoefficient, itemHandler.Luck.ValueInt)) return;
            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;
            if (InProcChain(damageEvent.ProcChainBranch)) return;

            hits.Clear();
            procTargets.Clear();

            int maxTargets = Mathf.CeilToInt(data.MaxTargets.GetValue(stacks));

            for (int i = 0; i < maxTargets; i++)
            {
                Transform target = TargetAwareness.GetClosestTargetToDirection(
                    damageEvent.Receiver.transform.position,
                    damageEvent.Direction,
                    data.Radius.GetValue(stacks),
                    data.HitLayers,
                    data.BlockLayers,
                    targetFilter
                    );

                if (target != null)
                {
                    procTargets.Add(target);
                }
                else
                {
                    break;
                }
            }

            Vector2 direction = damageEvent.Direction;

            for (int i = 0; i < procTargets.Count; i++)
            {
                if (procTargets[i].TryGetComponent(out Damageable damageable))
                {
                    if (i > 0)
                    {
                        direction = (procTargets[i].position - procTargets[i - 1].position).normalized;
                    }

                    List<IProcSource> newProcChainBranch = new List<IProcSource>(damageEvent.ProcChainBranch) { Data };
                    DamageInfo damage = new DamageInfo(damageEvent.BaseDamage, data.ArmorPenetration, data.ProcCoefficient)
                    {
                        hit = true,
                        direction = direction
                    };
                    damageable.DealDamage(damage, new DamageableEventSource(source, Tag.None), newProcChainBranch);
                }
            }
        }

        private bool CanTarget(GameObject target)
        {
            if (target == source)
            {
                return false;
            }

            if (procTargets.Contains(target.transform))
            {
                return false;
            }

            if (teamManager.IsAlly(source, target))
            {
                return false;
            }

            return true;
        }
    }
}