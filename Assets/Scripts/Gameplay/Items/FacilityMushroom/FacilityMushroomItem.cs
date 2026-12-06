using UnityEngine;
using VContainer;
using Zeke.Abilities;
using Zeke.DamageSystem;
using Zeke.PoolableGameObjects;
using Zeke.TeamSystem;

namespace Zeke.Items
{
    public class FacilityMushroomItem : Item
    {
        public override ItemData Data => data;
        private readonly FacilityMushroomItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private GameObjectPool<DamageAreaEffect> pool;

        private IObjectResolver resolver;
        private TeamManager teamManager;

        public FacilityMushroomItem(FacilityMushroomItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        [Inject]
        public void Construct(IObjectResolver resolver, TeamManager teamManager)
        {
            this.resolver = resolver;
            this.teamManager = teamManager;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out AbilityController abilityController))
            {
                abilityController.onAbilityUsed.Subscribe(OnAbilityUsed, data.ProcPriority);
            }

            pool = resolver.CreatePool<DamageAreaEffect>();
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out AbilityController abilityController))
            {
                abilityController.onAbilityUsed.Unsubscribe(OnAbilityUsed);
            }
        }

        private void OnAbilityUsed(IAbility ability)
        {
            if (ability.CooldownTime < data.MinCooldownRequired) return;
            if (!RollProc(data.ProcChance.GetValue(stacks), 1f, itemHandler.Luck.ValueInt)) return;

            DamageAreaEffect areaEffect = pool.Get(data.Prefab);

            float radius = ability.CooldownTime * 0.5f;
            float damage = ability.CooldownTime * stacks;

            int ticks = Mathf.Max(1, Mathf.FloorToInt(ability.CooldownTime));

            DamageData damageData = new DamageData(damage, data.ArmorPenetration, data.ProcCoefficient);
            areaEffect.CreateAreaEffect(ticks, data.TickInterval, radius, damageData, source, teamManager.GetTeam(source));
            areaEffect.transform.position = source.transform.position;

            areaEffect.gameObject.SetActive(true);
        }
    }
}