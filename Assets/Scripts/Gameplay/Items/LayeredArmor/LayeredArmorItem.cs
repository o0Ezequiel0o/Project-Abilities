using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class LayeredArmorItem : Item
    {
        public override ItemData Data => data;
        private readonly LayeredArmorItemData data;

        private readonly GameObject source;

        public LayeredArmorItem(LayeredArmorItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onPreTakeDamage.Subscribe(OnTakeDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onPreTakeDamage.Unsubscribe(OnTakeDamage);
            }
        }

        private void OnTakeDamage(IPreDealDamageEvent damageEvent)
        {
            damageEvent.FlatAccumulator -= data.FlatDamageReduction.GetValue(stacks);
        }
    }
}