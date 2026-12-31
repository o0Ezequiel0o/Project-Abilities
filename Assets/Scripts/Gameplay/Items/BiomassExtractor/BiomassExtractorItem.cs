using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.PoolableGameObjects;
using Zeke.FloatingOrbs;
using Zeke.Stats;
using Zeke.Tags;

namespace Zeke.Items
{
    public class BiomassExtractorItem : Item
    {
        public override ItemData Data => data;

        private readonly GameObject source;
        private readonly BiomassExtractorItemData data;

        private DamageableEventListener damageListener;
        private GameObjectPool<FloatingOrb> floatingOrbs;

        private Damageable damageable;
        private ItemHandler itemHandler;

        private StatFlatModifier tempHealth;
        private float timer = 0f;

        public BiomassExtractorItem(GameObject source, BiomassExtractorItemData data)
        {
            this.source = source;
            this.data = data;
        }

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            floatingOrbs = resolver.CreatePool<FloatingOrb>();
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out damageListener))
            {
                damageListener.OnKill.Subscribe(OnKill, data.ProcPriority);
            }

            if (source.TryGetComponent(out damageable))
            {
                tempHealth = new StatFlatModifier().Apply(damageable.Health.Max);
            }

            itemHandler = source.GetComponent<ItemHandler>();
        }

        public override void OnRemoved()
        {
            if (damageListener != null)
            {
                damageListener.OnKill.Unsubscribe(OnKill);
            }

            floatingOrbs?.Clear();
            tempHealth.Remove();
        }

        public override void OnUpdate()
        {
            timer += Time.deltaTime;

            if (timer >= data.DecayTickDuration)
            {
                tempHealth?.UpdateValue(Mathf.Max(0f, tempHealth.Value - data.TempHealthDecay));
                timer -= data.DecayTickDuration;
            }
        }

        private void OnKill(IKillEvent killEvent)
        {
            if (killEvent.Receiver == null) return;
            if (!RollProc(data.ProcChance, 1f, itemHandler.Luck.ValueInt)) return;

            FloatingOrb floatingOrb = floatingOrbs.Get(data.Prefab);
            floatingOrb.transform.position = killEvent.Receiver.transform.position;
            floatingOrb.gameObject.SetActive(true);
            floatingOrb.Launch(source.transform, OnTargetReached);
        }

        private void OnTargetReached(TargetReachedContext ctx)
        {
            if (ctx.target.gameObject != source) return;
            if (damageable == null) return;

            float health = damageable.Health.Current;
            float maxHealth = damageable.Health.Max.Value;

            bool fullHealth = health == maxHealth;

            if (fullHealth)
            {
                float extraTempHealth = data.TempHealth.GetValue(stacks);
                tempHealth.UpdateValue(tempHealth.Value + extraTempHealth);
            }
            else
            {
                float healing = data.Healing.GetValue(stacks);
                HealInfo healInfo = new HealInfo(healing, data.ProcCoefficient, damageable.Health.Type);
                damageable.GiveHealing(healInfo, new DamageableEventSource(source, Tag.None));
            }
        }
    }
}