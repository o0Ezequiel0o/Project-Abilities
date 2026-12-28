using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Tags;

namespace Zeke.Items
{
    public class ProteinBarItem : Item
    {
        public override ItemData Data => data;
        private readonly ProteinBarItemData data;

        private readonly GameObject source;

        private Damageable damageable;

        private float accumulatedDistance = 0f;
        private Vector3 lastPosition = Vector3.zero;

        private bool hasRequiredComponents = false;

        public ProteinBarItem(ProteinBarItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            hasRequiredComponents = source.TryGetComponent(out damageable);
            lastPosition = source.transform.position;
        }

        public override void OnUpdate()
        {
            if (!hasRequiredComponents) return;

            float distance = Vector2.Distance(lastPosition, source.transform.position);
            accumulatedDistance += distance;

            if (accumulatedDistance > data.DistanceRequired)
            {
                HealInfo heal = new HealInfo(data.Healing.GetValue(stacks), data.ProcCoefficient, data.HealthType);
                damageable.GiveHealing(heal, new DamageableEventSource(source, source, Tag.None));
                accumulatedDistance = 0f;
            }

            lastPosition = source.transform.position;
        }
    }
}