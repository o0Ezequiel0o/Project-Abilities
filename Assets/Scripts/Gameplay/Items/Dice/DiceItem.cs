using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    public class DiceItem : Item
    {
        public override ItemData Data => data;
        private readonly DiceItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private StatFlatModifier luckModifier;

        public DiceItem(DiceItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();
            luckModifier = new StatFlatModifier().Apply(itemHandler.Luck);
        }

        public override void OnRemoved()
        {
            luckModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            luckModifier?.UpdateValue(data.ExtraLuck.GetValue(stacks));
        }
    }
}