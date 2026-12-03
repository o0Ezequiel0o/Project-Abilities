using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Items;
using Zeke.Modding;

namespace Zeke.TestingGrounds
{
    [CreateAssetMenu(fileName = "Testing Grounds", menuName = "Modding/Mods/Testing Grounds", order = 1)]
    public class TestContent : Mod
    {
        [SerializeField] private List<ItemData> items;
        [SerializeField] private List<Character> enemies;
        [SerializeField] private List<GameLevel> levels;

        [Header("Patching")]
        [SerializeField] private List<GameLevel> removeLevels;

        private LevelRegistry levelRegistry;
        private ItemRegistry itemRegistry;
        private EnemyRegistry enemyRegistry;

        [Inject]
        public void Construct(LevelRegistry levelRegistry, ItemRegistry itemRegistry, EnemyRegistry enemyRegistry)
        {
            this.levelRegistry = levelRegistry;
            this.itemRegistry = itemRegistry;
            this.enemyRegistry = enemyRegistry;
        }

        public override void Enable()
        {
            levelRegistry.RemoveLevels(removeLevels);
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