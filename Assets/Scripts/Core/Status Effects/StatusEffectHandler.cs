using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Collections;

namespace Zeke.StatusEffects
{
    public class StatusEffectHandler : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Gives immunity to anything equal or inheriting from this status effect.")]
        private readonly List<StatusEffectData> immunity = new List<StatusEffectData>();

        public bool Immune => immunitySources.Count > 0;

        public List<StatusEffect> StatusEffects => statusEffects;

        /// <summary> Called before any effect is applied. Returns the data of the status effect, source and stacks to apply. </summary>
        public readonly OrderedAction<EffectApplyInfo> onStatusEffect = new OrderedAction<EffectApplyInfo>();

        public readonly OrderedAction<StatusEffect> onEffectApplied = new OrderedAction<StatusEffect>();
        public readonly OrderedAction<StatusEffect> onStacksApplied = new OrderedAction<StatusEffect>();
        public readonly OrderedAction<StatusEffect> onEffectRemoved = new OrderedAction<StatusEffect>();
        public readonly OrderedAction<StatusEffect> onStacksRemoved = new OrderedAction<StatusEffect>();

        private readonly List<StatusEffect> statusEffects = new List<StatusEffect>();
        private readonly List<StatusEffect> pendingRemovals = new List<StatusEffect>();
        private readonly HashSet<ImmunitySourceID> immunitySources = new HashSet<ImmunitySourceID>();

        private IObjectResolver resolver;
        private bool isTicking;

        public class ImmunitySourceID { }

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public bool ApplyEffect(StatusEffectData statusEffectData, GameObject source)
        {
            return ApplyEffect(statusEffectData, source, 1);
        }

        public bool ApplyEffect(StatusEffectData statusEffectData, GameObject source, int stacks)
        {
            if (stacks < 0) return false;

            if (stacks == 0)
            {
                return OverrideEffect(statusEffectData);
            }

            onStatusEffect?.Invoke(new EffectApplyInfo(statusEffectData, source, stacks));

            if (IsImmuneToStatusEffect(statusEffectData) || (Immune && !statusEffectData.AlwaysApply)) return false;

            if (TryGetActiveStatusEffect(statusEffectData, out StatusEffect statusEffect))
            {
                if (statusEffectData.IsOverrideable)
                {
                    statusEffect.ApplyOverride(statusEffectData);
                }

                return ApplyStacks(statusEffect, stacks);
            }
            else
            {
                AddNewStatusEffect(statusEffectData, source, stacks);
                return true;
            }
        }

        private bool IsImmuneToStatusEffect(StatusEffectData statusEffectData)
        {
            for (int i = 0; i < immunity.Count; i++)
            {
                if (statusEffectData == immunity[i] || statusEffectData.BaseEffectData == immunity[i])
                {
                    return true;
                }
            }

            return false;
        }

        public bool OverrideEffect(StatusEffectData statusEffectData)
        {
            if (!statusEffectData.IsOverrideable) return false;

            if (IsImmuneToStatusEffect(statusEffectData) || (Immune && !statusEffectData.AlwaysApply)) return false;

            if (TryGetActiveStatusEffect(statusEffectData, out StatusEffect statusEffect))
            {
                statusEffect.ApplyOverride(statusEffectData);
                return true;
            }

            return false;
        }

        public void RemoveEffect(StatusEffectData statusEffectData)
        {
            RemoveEffect(statusEffectData, int.MaxValue);
        }

        public void RemoveEffect(StatusEffectData statusEffectData, int stacks)
        {
            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (statusEffectData.BaseEffectData == statusEffects[i].Data.BaseEffectData && !pendingRemovals.Contains(statusEffects[i]))
                {
                    RemoveEffect(statusEffects[i], stacks);
                    return;
                }
            }
        }

        public void RemoveEffect(StatusEffect statusEffect)
        {
            RemoveEffect(statusEffect, int.MaxValue);
        }

        public void RemoveEffect(StatusEffect statusEffect, int stacks)
        {
            if (!statusEffects.Contains(statusEffect) || pendingRemovals.Contains(statusEffect)) return;

            int maxStacks = Mathf.Min(stacks, statusEffect.stacks);

            statusEffect.stacks -= maxStacks;
            statusEffect.OnStacksRemoved(maxStacks);
            onStacksRemoved?.Invoke(statusEffect);

            if (statusEffect.stacks <= 0)
            {
                statusEffect.OnRemove();
                onEffectRemoved?.Invoke(statusEffect);

                if (isTicking)
                {
                    pendingRemovals.Add(statusEffect);
                }
                else
                {
                    statusEffects.Remove(statusEffect);
                    RefreshEnabledState();
                }
            }
        }

        public bool TryGetActiveStatusEffect(StatusEffectData statusEffect, out StatusEffect activeStatusEffect)
        {
            activeStatusEffect = null;

            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (statusEffects[i].Data.BaseEffectData == statusEffect.BaseEffectData && !pendingRemovals.Contains(statusEffects[i]))
                {
                    activeStatusEffect = statusEffects[i];
                    return true;
                }
            }

            return false;
        }

        public bool HasStatusEffect(StatusEffectData statusEffect)
        {
            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (statusEffects[i].Data.BaseEffectData == statusEffect.BaseEffectData && !pendingRemovals.Contains(statusEffects[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public void ApplyImmunityToStatusEffect(StatusEffectData statusEffect)
        {
            immunity.Add(statusEffect);
        }

        public void RemoveImmunityToStatusEffect(StatusEffectData statusEffect)
        {
            immunity.Remove(statusEffect);
        }

        public void AddImmunitySource(ImmunitySourceID id)
        {
            immunitySources.Add(id);
        }

        public void RemoveImmunitySource(ImmunitySourceID id)
        {
            immunitySources.Remove(id);
        }

        private void Awake()
        {
            RefreshEnabledState();
        }

        private void Update()
        {
            isTicking = true;

            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (!pendingRemovals.Contains(statusEffects[i]))
                {
                    statusEffects[i].OnUpdate();
                }
            }

            isTicking = false;

            FlushPendingRemovals();
        }

        private void LateUpdate()
        {
            isTicking = true;

            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (!pendingRemovals.Contains(statusEffects[i]))
                {
                    statusEffects[i].OnLateUpdate();
                }
            }

            isTicking = false;

            FlushPendingRemovals();
        }

        private void OnDestroy()
        {
            for (int i = 0; i < statusEffects.Count; i++)
            {
                statusEffects[i].OnDestroy();
            }
        }

        private void FlushPendingRemovals()
        {
            if (pendingRemovals.Count == 0) return;

            for (int i = 0; i < pendingRemovals.Count; i++)
            {
                statusEffects.Remove(pendingRemovals[i]);
            }

            pendingRemovals.Clear();
            RefreshEnabledState();
        }

        private void RefreshEnabledState()
        {
            if (!enabled && statusEffects.Count > 0)
            {
                enabled = true;
            }
            else if (enabled && statusEffects.Count == 0)
            {
                enabled = false;
            }
        }

        private StatusEffect AddNewStatusEffect(StatusEffectData statusEffectData, GameObject source, int stacks)
        {
            StatusEffect statusEffect = statusEffectData.CreateEffect(this, gameObject, source);

            statusEffect.Inject(resolver);
            statusEffect.Initialize();

            statusEffects.Add(statusEffect);
            onEffectApplied?.Invoke(statusEffect);

            ApplyStacks(statusEffect, stacks);

            RefreshEnabledState();
            return statusEffect;
        }

        private bool ApplyStacks(StatusEffect statusEffect, int stacks)
        {
            int stacksToApply = Mathf.Min(stacks, statusEffect.Data.MaxStacks - statusEffect.stacks);

            if (stacksToApply > 0)
            {
                statusEffect.stacks += stacksToApply;
                statusEffect.OnStacksApplied(stacksToApply);
                onStacksApplied?.Invoke(statusEffect);
                return true;
            }

            return false;
        }

        public readonly struct EffectApplyInfo
        {
            public readonly StatusEffectData data;
            public readonly GameObject source;
            public readonly int stacks;

            public EffectApplyInfo(StatusEffectData data, GameObject source, int stacks)
            {
                this.data = data;
                this.source = source;
                this.stacks = stacks;
            }
        }
    }
}