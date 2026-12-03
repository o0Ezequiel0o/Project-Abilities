using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Items;

namespace Zeke.Modding
{
    [CreateAssetMenu(fileName = "Core", menuName = "Modding/Mods/Core", order = -1)]
    public class Core : Mod
    {
        [SerializeField] private List<ItemData> items;
        [SerializeField] private List<Character> enemies;
        [SerializeField] private List<GameLevel> levels;

        private ItemRegistry itemRegistry;
        private LevelRegistry levelRegistry;
        private EnemyRegistry enemyRegistry;

        [Inject]
        public void Construct(ItemRegistry itemRegistry, LevelRegistry levelRegistry, EnemyRegistry enemyRegistry)
        {
            this.itemRegistry = itemRegistry;
            this.levelRegistry = levelRegistry;
            this.enemyRegistry = enemyRegistry;
        }

        public override void Enable()
        {
            levelRegistry.AddLevels(levels);
            itemRegistry.Add(items);

            enemyRegistry.Add(enemies);
        }

        public override void Disable()
        {
            throw new System.NotImplementedException();
        }
    }
}