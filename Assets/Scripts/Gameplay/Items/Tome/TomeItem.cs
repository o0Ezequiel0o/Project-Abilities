using UnityEngine;
using Zeke.Stats;
using Zeke.UpgradeSystem;

namespace Zeke.Items
{
    public class TomeItem : Item
    {
        public override ItemData Data => data;
        private readonly TomeItemData data;

        private readonly GameObject source;

        private StatFlatModifier xpMultiplierflatModifier;

        public TomeItem(TomeItemData data, ItemHandler _, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out LevelHandler levelHandler))
            {
                xpMultiplierflatModifier = new StatFlatModifier().Apply(levelHandler.ExperienceMultiplier);
            }
        }

        public override void OnRemoved()
        {
            xpMultiplierflatModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            xpMultiplierflatModifier?.UpdateValue(data.XPFlatMult.GetValue(stacks));
        }
    }
}