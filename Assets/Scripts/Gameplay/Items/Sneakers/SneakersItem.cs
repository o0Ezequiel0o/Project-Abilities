using UnityEngine;
using Zeke.Entities;
using Zeke.Stats;

namespace Zeke.Items
{
    public class SneakersItem : Item
    {
        public override ItemData Data => data;
        private readonly SneakersItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private StatFlatModifier moveSpeedModifier;

        public SneakersItem(SneakersItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();
            
            if (source.TryGetComponent(out EntityMove entityMove))
            {
                moveSpeedModifier = new StatFlatModifier().Apply(entityMove.MoveSpeed);
            }
        }

        public override void OnRemoved()
        {
            moveSpeedModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            moveSpeedModifier.UpdateValue(data.ExtraMoveSpeed.GetValue(stacks));
        }
    }
}