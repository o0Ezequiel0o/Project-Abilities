using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.PoolableGameObjects;
using Zeke.Projectiles;
using Zeke.TeamSystem;

namespace Zeke.Items
{
    public class MagneticBootsItem : Item
    {
        public override ItemData Data => data;
        private readonly MagneticBootsItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private Vector3 lastPosition;

        private float accumulatedDistance = 0f;

        private readonly GameObjectPool<HomingOrbProjectile> homingOrbs = new GameObjectPool<HomingOrbProjectile>();
        private readonly List<RaycastHit2D> rayHits = new List<RaycastHit2D>();
        
        private TeamManager teamManager;

        public MagneticBootsItem(MagneticBootsItemData data, ItemHandler itemHandler, GameObject source)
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
            lastPosition = source.transform.position;
        }

        public override void OnRemoved()
        {
            homingOrbs.Clear();
        }

        public override void OnUpdate()
        {
            accumulatedDistance += Vector3.Distance(lastPosition, source.transform.position);

            if (accumulatedDistance >= data.DistanceRequired)
            {
                FireHomingOrb();
                accumulatedDistance = 0f;
            }

            lastPosition = source.transform.position;
        }

        private void FireHomingOrb()
        {
            HomingOrbProjectile homingOrb = homingOrbs.Get(data.Prefab);
            DamageData damageData = new DamageData(data.OrbDamage.GetValue(stacks), data.ArmorPenetration, data.ProcCoefficient);
            homingOrb.Launch(source.transform.position, data.OrbSpeed, -source.transform.up, data.OrbRange, damageData, data.OrbPierce, source, teamManager.GetTeam(source));

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.TargetLayers, useLayerMask = true };
            int hitsAmount = Physics2D.CircleCast(source.transform.position, data.FindTargetRange, Vector2.zero, contactFilter, rayHits, 0f);

            for (int i = 0; i < hitsAmount; i++)
            {
                if (rayHits[i].collider.gameObject == source) continue;
                if (teamManager.IsAlly(source, rayHits[i].collider.gameObject)) continue;

                homingOrb.SetTarget(rayHits[i].transform);
                break;
            }

            homingOrb.gameObject.SetActive(true);
        }
    }
}