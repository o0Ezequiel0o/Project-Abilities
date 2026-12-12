using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    public class GenericSpinner<T> : AbilityModule, IActiveTickableModule, ILateTickableModule where T : Component
    {
        private readonly GenericSpinnerData<T> data;

        protected readonly Stat distance;
        protected readonly Stat amount;
        protected readonly Stat speed;

        protected GameObject source;
        protected Ability ability;
        protected AbilityController controller;

        protected Spinner<T> spinnerInstance;

        private IObjectResolver resolver;

        public GenericSpinner(GenericSpinnerData<T> data, Stat distance, Stat amount, Stat speed)
        {
            this.data = data;
            this.distance = distance;
            this.amount = amount;
            this.speed = speed;
        }

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        protected virtual void OnSpinnerInitialization(List<T> spawnedObjects) { }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding) { }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.source = source;
            this.ability = ability;
            this.controller = controller;

            spinnerInstance = new Spinner<T>(resolver);
            spinnerInstance.OnInitialization += OnSpinnerInitialization;

            ticker.RegisterActiveTickable(this);
            ticker.RegisterLateTickable(this);
        }

        protected void InitializeSpinner(float distance, float speed, int amount)
        {
            if (data.Prefab.TryGetComponent(out T prefabComponent))
            {
                spinnerInstance.InitializeSpinner(null, prefabComponent, distance, speed, amount);
            }
        }

        protected void DestroySpinner()
        {
            spinnerInstance?.Destroy();
            spinnerInstance = null;
        }

        public void UpdateActive()
        {
            spinnerInstance?.Update();
        }

        public void LateUpdate()
        {
            if (spinnerInstance.Pivot != null)
            {
                spinnerInstance.Pivot.transform.position = source.transform.position;
            }
        }

        public override void Destroy()
        {
            spinnerInstance?.Destroy();
            spinnerInstance = null;
        }

        public override void Upgrade(int levels)
        {
            distance.Upgrade(levels);
            speed.Upgrade(levels);
            amount.Upgrade(levels);
        }
    }
}