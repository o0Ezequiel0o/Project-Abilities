using UnityEngine;
using Zeke.Abilities;
using Zeke.PoolableGameObjects;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using VContainer;

namespace Zeke.Items
{
    public class BombBagItem : Item
    {
        public override ItemData Data => data;
        private readonly BombBagItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private float timer = 0f;

        private GameObjectPool<BombItemBomb> bombs;

        private IObjectResolver resolver;
        private TeamManager teamManager;

        public BombBagItem(BombBagItemData data, ItemHandler itemHandler, GameObject source)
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
            bombs = resolver.CreatePool<BombItemBomb>();

            if (source.TryGetComponent(out AbilityController abilityController))
            {
                abilityController.onAbilityUsed.Subscribe(OnAbilityUsed, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out AbilityController abilityController))
            {
                abilityController.onAbilityUsed.Unsubscribe(OnAbilityUsed);
            }
        }

        public override void OnUpdate()
        {
            timer += Time.deltaTime;
        }

        private void OnAbilityUsed(IAbility ability)
        {
            if (timer < data.Cooldown) return;

            if (ability.Type == data.AbilityType)
            {
                SpawnBomb();
                timer = 0f;
            }
        }

        private void SpawnBomb()
        {
            float damage = data.Damage.GetValue(stacks);
            BombItemBomb bomb = bombs.Get(data.BombPrefab);

            bomb.transform.SetPositionAndRotation(source.transform.position, Quaternion.identity);

            DamageData damageData = new DamageData(damage, data.ArmorPenetration, data.ProcCoefficient);
            bomb.StartFuse(data.Fuse, data.Radius, damageData, data.Knockback, source, teamManager.GetTeam(source));

            bomb.gameObject.SetActive(true);
        }
    }
}