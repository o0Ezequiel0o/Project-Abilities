using UnityEngine;
using Zeke.Abilities;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class RewindVinylItem : Item
    {
        public override ItemData Data => data;

        private readonly GameObject source;
        private readonly RewindVinylItemData data;

        private DamageableEventListener damageListener;
        private AbilityController abilityController;
        private ItemHandler itemHandler;

        private bool hasComponents = false;
        private float lastActivated = float.NegativeInfinity;

        public RewindVinylItem(GameObject source, RewindVinylItemData data)
        {
            this.source = source;
            this.data = data;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (!source.TryGetComponent(out damageListener)) return;
            if (!source.TryGetComponent(out abilityController)) return;

            itemHandler = source.GetComponent<ItemHandler>();
            damageListener.OnHit.Subscribe(OnHit);

            hasComponents = true;
        }

        public override void OnRemoved()
        {
            if (!hasComponents) return;
            damageListener.OnHit.Unsubscribe(OnHit);
        }

        private void OnHit(IHitDamageEvent damageEvent)
        {
            if (lastActivated + data.Cooldown.GetValue(stacks) > Time.time) return;
            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;
            if (!RollProc(data.Chance.GetValue(stacks), damageEvent.ProcCoefficient, itemHandler.Luck.ValueInt)) return;

            lastActivated = Time.time;
            AbilityType[] abilityTypes = Ability.AbilityTypes;

            for (int i = 0; i < abilityTypes.Length; i++)
            {
                IAbility ability = abilityController.GetAbilityTypeSlot(abilityTypes[i]).CurrentAbility;
                ability?.SetCooldownTimer(ability.CooldownTimer + data.ReduceAmount);
            }
        }
    }
}