using System.Collections.Generic;
using UnityEngine;
using Zeke.Abilities;
using System;
using Zeke.UpgradeSystem;

namespace Zeke.Items
{
    public class BasicMagicBookItem : Item
    {
        public override ItemData Data => data;
        private readonly BasicMagicBookItemData data;

        private readonly GameObject source;

        private readonly List<AbilityType> validUpgradeTypes = new List<AbilityType>();

        public BasicMagicBookItem(BasicMagicBookItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out LevelHandler levelHandler))
            {
                levelHandler.onLevelUp.Subscribe(OnLevelUp, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out LevelHandler levelHandler))
            {
                levelHandler.onLevelUp.Unsubscribe(OnLevelUp);
            }
        }

        private void OnLevelUp(LevelHandler.LevelUpInfo levelUpInfo)
        {
            if (source.TryGetComponent(out AbilityController abilityController))
            {
                validUpgradeTypes.Clear();

                foreach (AbilityType abilityType in Ability.AbilityTypes)
                {
                    if (abilityController.AbilityTypeSlots[abilityType].Abilities.Count > 0)
                    {
                        validUpgradeTypes.Add(abilityType);
                    }
                }

                if (validUpgradeTypes.Count <= 0) return;

                AbilityType randomAbilityType = validUpgradeTypes[UnityEngine.Random.Range(0, validUpgradeTypes.Count)];
                IUpgradable upgradable = abilityController.AbilityTypeSlots[randomAbilityType];
                upgradable.Upgrade(Mathf.FloorToInt(data.Levels.GetValue(stacks)));
            }
        }
    }
}