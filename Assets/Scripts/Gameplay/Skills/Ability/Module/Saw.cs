using System.Collections.Generic;
using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.StatusEffects;
using VContainer;
using VContainer.Unity;
using Zeke.Tags;

namespace Zeke.Abilities.Modules
{
    public class Saw : AbilityModule, IActiveTickableModule, ILateTickableModule
    {
        private readonly SawData data;

        private readonly Stat damage;
        private readonly Stat damageCooldown;

        private Vector3 CastPosition => spawn.position + (spawn.up * data.CastDistance);

        private Transform spawn;
        private GameObject source;
        private GameObject sawInstance;

        private float timer = 0f;

        private readonly List<Collider2D> hits = new List<Collider2D>();

        private IObjectResolver resolver;
        private TeamManager teamManager;

        public Saw(SawData data, Stat damage, Stat damageCooldown)
        {
            this.data = data;
            this.damage = damage;
            this.damageCooldown = damageCooldown;
        }

        [Inject]
        public void Construct(IObjectResolver resolver, TeamManager teamManager)
        {
            this.resolver = resolver;
            this.teamManager = teamManager;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.spawn = spawn;
            this.source = source;

            if (data.Prefab != null)
            {
                sawInstance = resolver.Instantiate(data.Prefab, source.transform.position, Quaternion.identity);
                sawInstance.SetActive(false);
            }

            ticker.RegisterActiveTickable(this);
            ticker.RegisterLateTickable(this);
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            if (sawInstance == null) return;

            if (!sawInstance.activeSelf)
            {
                sawInstance.SetActive(true);
            }
        }

        public override void Deactivate()
        {
            if (sawInstance == null) return;

            if (sawInstance.activeSelf)
            {
                sawInstance.SetActive(false);
            }
        }

        public void UpdateActive()
        {
            timer += Time.deltaTime;

            if (timer > damageCooldown.Value)
            {
                UpdateSawCollision();
                timer = 0f;
            }
        }

        public void LateUpdate()
        {
            sawInstance.transform.position = CastPosition;
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            damage.Upgrade(levels);
            damageCooldown.Upgrade(levels);
        }

        public override void Destroy()
        {
            if (sawInstance == null) return;
            Object.Destroy(sawInstance);
        }

        private void UpdateSawCollision()
        {
            hits.Clear();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.HitLayers, useLayerMask = true };
            Physics2D.OverlapCircle(CastPosition, data.DamageRadius, contactFilter, hits);

            for (int i = 0; i < hits.Count; i++)
            {
                if (hits[i].gameObject == source) continue;

                if (!IsBlockedByObstacle(spawn.position, hits[i].transform.position))
                {
                    OnHit(hits[i].gameObject);
                }
            }
        }

        private bool IsBlockedByObstacle(Vector3 start, Vector3 end)
        {
            return Physics2D.Linecast(start, end, data.BlockLayers);
        }

        private void OnHit(GameObject gameObject)
        {
            if (teamManager.IsAlly(source, gameObject)) return;

            if (gameObject.TryGetComponent(out Damageable damageable))
            {
                DamageInfo damageInfo = new DamageInfo(damage.Value, data.ArmorPenetration, data.ProcCoefficient)
                {
                    direction = (damageable.transform.position - source.transform.position).normalized
                };

                damageable.DealDamage(damageInfo, new DamageableEventSource(source, source, Tag.None));
            }

            bool statusEffectRollSuccess = data.EffectProcChance > Random.Range(0, 100);

            if (statusEffectRollSuccess && gameObject.TryGetComponent(out StatusEffectHandler statusEffectHandler))
            {
                statusEffectHandler.ApplyEffect(data.Effect, source);
            }
        }
    }
}