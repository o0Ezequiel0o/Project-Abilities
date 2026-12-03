using VContainer;

namespace Zeke.StatusEffects
{
    public abstract class StatusEffect
    {
        public abstract StatusEffectData Data { get; }

        public int stacks;

        public virtual void Inject(IObjectResolver resolver)
        {
            resolver.Inject(this);
        }

        public virtual void ApplyOverride(StatusEffectData @override) { }

        public abstract void Initialize();

        public abstract void OnStacksApplied(int stacks);

        public abstract void OnStacksRemoved(int stacks);

        public abstract void OnUpdate();

        public abstract void OnLateUpdate();

        public abstract void OnRemove();

        public abstract void OnDestroy();
    }

    public abstract class StatusEffect<TData> : StatusEffect where TData : StatusEffectData
    {
        public virtual void ApplyOverride(TData @override) { }

        public sealed override void ApplyOverride(StatusEffectData @override)
        {
            if (!Data.IsOverrideable) return;

            if (@override is TData typedData)
            {
                ApplyOverride(typedData);
            }
        }
    }
}