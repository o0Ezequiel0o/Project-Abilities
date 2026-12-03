using System.Collections.Generic;
using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Entities;
using VContainer;

namespace Zeke.Items
{
    public class HitlistItem : Item
    {
        public override ItemData Data => data;
        private readonly HitlistItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private GameObject visualInstance;
        private Transform target;

        private float timer = 0f;

        private bool HasTarget => target != null && target.gameObject.activeInHierarchy;

        private readonly List<Collider2D> hits = new List<Collider2D>();

        private IRunWorldCanvas worldCanvas;
        private TeamManager teamManager;

        public HitlistItem(HitlistItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        [Inject]
        public void Construct(IRunWorldCanvas worldCanvas, TeamManager teamManager)
        {
            this.worldCanvas = worldCanvas;
            this.teamManager = teamManager;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnDealDamage.Subscribe(OnDealDamage, data.ProcPriority);
            }

            visualInstance = Object.Instantiate(data.TargetVisual, worldCanvas.Root);
            visualInstance.SetActive(false);
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnDealDamage.Unsubscribe(OnDealDamage);
            }

            Object.Destroy(visualInstance);
        }

        public override void OnUpdate()
        {
            timer += Time.deltaTime;

            if (timer >= data.Duration)
            {
                FindNewTarget();
                timer = 0f;
            }

            if (!visualInstance.activeSelf)
            {
                return;
            }

            if (!HasTarget)
            {
                visualInstance.SetActive(false);
            }
            else
            {
                visualInstance.transform.position = target.transform.position;
            }
        }

        private void OnDealDamage(Damageable.IDealDamageEvent damageEvent)
        {
            if (damageEvent.Receiver.gameObject == source) return;
            if (damageEvent.Receiver.transform != target) return;

            damageEvent.Multiplier.Multiply(data.DamageMultiplier.GetValue(stacks));
        }

        private void FindNewTarget()
        {
            hits.Clear();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.TargetLayers, useLayerMask = true };
            int hitsAmount = Physics2D.OverlapCircle(source.transform.position, data.SearchRadius, contactFilter, hits);

            for (int i = 0; i < hitsAmount; i++)
            {
                GameObject newTarget = hits[i].gameObject;

                if (newTarget == source) continue;
                if (teamManager.IsAlly(source, newTarget)) continue;
                if (!newTarget.TryGetComponent(out EntityTypeIdentifier entityTypeIdentifier)) continue;

                if (!data.ValidTypes.Contains(entityTypeIdentifier.Type)) continue;

                target = newTarget.transform;
            }

            if (HasTarget)
            {
                visualInstance.SetActive(true);
            }
        }
    }
}