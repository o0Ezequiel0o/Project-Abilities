using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class WreckingBallItem : Item
    {
        public override ItemData Data => data;
        private readonly WreckingBallItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private Physics physics;
        private Damageable damageable;

        private StatFlatModifier armorModifier;

        public WreckingBallItem(WreckingBallItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out physics) && source.TryGetComponent(out damageable))
            {
                armorModifier = new StatFlatModifier(derived : true).Apply(damageable.Armor);
            }
        }

        public override void OnRemoved()
        {
            armorModifier?.Remove();
        }

        public override void OnUpdate()
        {
            if (physics == null || damageable == null) return;

            float speed = physics.Velocity.magnitude;
            float armor = data.ArmorPerMeter.GetValue(stacks);

            armorModifier?.UpdateValue(armor * speed);
        }
    }
}