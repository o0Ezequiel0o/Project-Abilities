using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using static Zeke.DamageSystem.Damageable;

namespace Zeke.Items
{
    public class GlassBallItem : Item
    {
        public override ItemData Data => data;
        private readonly GlassBallItemData data;

        private readonly GameObject source;

        private Damageable damageable;
        private GameObject visualInstance;

        private StatFlatModifier armorModifier;

        private bool active = false;
        private float timer = 0f;

        private bool hasComponents = false;

        public GlassBallItem(GlassBallItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            hasComponents = source.TryGetComponent(out damageable);

            if (hasComponents)
            {
                damageable.onPostTakeDamage.Subscribe(OnTakenDamage, data.ProcPriority);
                visualInstance = Object.Instantiate(data.ActiveVisual, source.transform);
                visualInstance.SetActive(false);

                armorModifier = new StatFlatModifier();
            }
        }

        public override void OnRemoved()
        {
            if (hasComponents)
            {
                damageable.onPostTakeDamage.Unsubscribe(OnTakenDamage);
                Object.Destroy(visualInstance);

                armorModifier?.Remove();
            }
        }

        public override void OnStacksAdded(int amount) => UpdateModifier();
        public override void OnStacksRemoved(int amount) => UpdateModifier();

        public override void OnUpdate()
        {
            if (active || !hasComponents) return;

            timer += Time.deltaTime;

            if (timer > data.Cooldown)
            {
                Activate();
                timer = 0f;
            }
        }

        private void Activate()
        {
            armorModifier?.Apply(damageable.Armor);
            visualInstance.SetActive(true);
            active = true;
        }

        private void Deactivate()
        {
            armorModifier?.Remove();
            visualInstance.SetActive(false);
            active = false;
        }

        private void UpdateModifier()
        {
            armorModifier?.UpdateValue(data.Armor.GetValue(stacks));
        }

        private void OnTakenDamage(IDealtDamageEvent _)
        {
            if (!active) return;
            Deactivate();
        }
    }
}