using UnityEngine;
using Zeke.Stats;
using Zeke.UpgradeSystem;

using static Zeke.Items.ItemHandler;

namespace Zeke.Items
{
    public class KnowledgeBookItem : Item
    {
        public override ItemData Data => data;
        private readonly KnowledgeBookItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private readonly Stat.Multiplier experienceMultiplier;
        private float extraTomeExperience;

        public KnowledgeBookItem(KnowledgeBookItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;

            experienceMultiplier = new Stat.Multiplier(1f);
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out LevelHandler levelHandler))
            {
                levelHandler.ExperienceMultiplier.AddMultiplier(experienceMultiplier);
            }

            extraTomeExperience = data.ExtraMultPerTome.GetValue(GetTomesAmount());

            itemHandler.OnItemAdded += OnItemAdded;
            itemHandler.OnItemRemoved += OnItemRemoved;
            itemHandler.OnStacksAdded += OnItemStacksUpdated;
            itemHandler.OnStacksRemoved += OnItemStacksUpdated;
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out LevelHandler levelHandler))
            {
                levelHandler.ExperienceMultiplier.RemoveMultiplier(experienceMultiplier);
            }

            itemHandler.OnItemAdded -= OnItemAdded;
            itemHandler.OnItemRemoved -= OnItemRemoved;
            itemHandler.OnStacksAdded -= OnItemStacksUpdated;
            itemHandler.OnStacksRemoved -= OnItemStacksUpdated;
        }

        public override void OnStacksAdded(int amount)
        {
            experienceMultiplier.UpdateMultiplier(data.XPMult.GetValue(stacks) + extraTomeExperience);
        }

        public override void OnStacksRemoved(int amount)
        {
            experienceMultiplier.UpdateMultiplier(data.XPMult.GetValue(stacks) + extraTomeExperience);
        }

        private int GetTomesAmount()
        {
            int tomes = 0;

            if (itemHandler.TryGetItem(data.TomeItem, out Item item))
            {
                tomes = item.stacks;
            }

            return tomes;
        }

        private void OnItemAdded(ItemData itemData)
        {
            if (itemData == data.TomeItem)
            {
                extraTomeExperience = data.ExtraMultPerTome.GetValue(GetTomesAmount());
                experienceMultiplier.UpdateMultiplier(data.XPMult.GetValue(stacks) + extraTomeExperience);
            }
        }

        private void OnItemRemoved(ItemData itemData)
        {
            if (itemData == data.TomeItem)
            {
                extraTomeExperience = data.ExtraMultPerTome.GetValue(GetTomesAmount());
                experienceMultiplier.UpdateMultiplier(data.XPMult.GetValue(stacks) + extraTomeExperience);
            }
        }

        private void OnItemStacksUpdated(ItemStackUpdate itemStackUpdate)
        {
            if (itemStackUpdate.itemData == data.TomeItem)
            {
                extraTomeExperience = data.ExtraMultPerTome.GetValue(GetTomesAmount());
                experienceMultiplier.UpdateMultiplier(data.XPMult.GetValue(stacks) + extraTomeExperience);
            }
        }
    }
}