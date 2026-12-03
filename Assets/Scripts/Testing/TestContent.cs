using System.Collections.Generic;
using UnityEngine;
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

        public override void Enable()
        {
            //RunLevelHandler.Instance.RemoveLevels(removeLevels);
            //RunLevelHandler.Instance.AddLevels(levels);

            //ItemRegistry.Instance.Add(items);
            //EnemyRegistry.Instance.Add(enemies);
        }

        public override void Disable()
        {
            throw new System.NotImplementedException();
        }
    }
}