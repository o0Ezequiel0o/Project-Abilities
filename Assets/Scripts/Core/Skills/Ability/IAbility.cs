using VContainer;

namespace Zeke.Abilities
{
    public interface IAbility
    {
        public AbilityData Data { get; }

        public int Level { get; }

        public int MaxCharges { get; }
        public int Charges { get; }

        public float ChargePercentage { get; }
        public float DurationPercentage { get; }

        public float CooldownTime { get; }
        public float CooldownTimer { get; }

        public float DurationTime { get; }
        public float DurationTimer { get; }

        public bool DurationActive { get; }

        public bool HasCharges { get; }

        public AbilityType Type { get; }

        public void Inject(IObjectResolver resolver);

        public void SetCooldownTimer(float amount);

        public void SetCharges(int amount);

        public void SetDuration(int amount);

        public void Initialize();

        public bool CanActivate();

        public bool TryActivate(bool holding);

        public void Disable();

        public void TryDeactivate();

        public void Update();

        public void LateUpdate();

        public void Destroy();

        public void QueueUpgrade(int levels);
    }
}