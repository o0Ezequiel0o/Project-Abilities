using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    public class DiceItem : Item
    {
        public override ItemData Data => data;
        private readonly DiceItemData data;

        private readonly GameObject source;

        private StatFlatModifier luckModifier;
        private ItemHandler itemHandler;

        public DiceItem(DiceItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            base.Initialize();
            itemHandler = source.GetComponent<ItemHandler>();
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