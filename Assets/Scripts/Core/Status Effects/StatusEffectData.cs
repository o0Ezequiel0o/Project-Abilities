using UnityEngine;
using UnityEngine.Localization;

namespace Zeke.StatusEffects
{
    public abstract class StatusEffectData : ScriptableObject
    {
        [Header("Display")]
        [SerializeField] private Sprite icon;
        [SerializeField] protected LocalizedString effectName;
        [SerializeField] protected LocalizedString description;

        [Header("Data")]
        [SerializeField] private bool alwaysApply;
        [SerializeField] private bool isOverrideable;

        [Space]

        [SerializeField, Min(1)] private int maxStacks = 1;
        [SerializeField] private StatusEffectType statusEffectType;

        public Sprite Icon => IsEffectDataRoot ? icon : BaseEffectData.icon;

        public string Name => effectName.GetLocalizedString();
        public abstract string Description { get; }

        public bool AlwaysApply => IsEffectDataRoot ? alwaysApply : BaseEffectData.alwaysApply;
        public bool IsOverrideable => IsEffectDataRoot ? isOverrideable : BaseEffectData.isOverrideable;

        public int MaxStacks => IsEffectDataRoot ? maxStacks : BaseEffectData.maxStacks;
        public StatusEffectType StatusEffectType => IsEffectDataRoot ? statusEffectType : BaseEffectData.statusEffectType;

        public abstract StatusEffectData BaseEffectData { get; }

        public bool IsEffectDataRoot => BaseEffectData == this;

        public abstract StatusEffect CreateEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source);
    }

    public abstract class StatusEffectData<TSelf> : StatusEffectData where TSelf : StatusEffectData<TSelf>
    {
        [SerializeField] private TSelf baseEffectData;

        public override StatusEffectData BaseEffectData => baseEffectData ?? this;

        public TSelf TypedBaseEffectData => baseEffectData;
    }
}