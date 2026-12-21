using UnityEngine;
using VContainer;
using Zeke.UpgradeSystem;

namespace Zeke.Abilities
{
    public abstract class AbilityModule : IUpgradable
    {
        //add a default implementation for Initialize and move OnInitialization after this

        /// <summary>
        /// Called when IObjectResolver is injected through dependency injection.
        /// </summary>
        public virtual void Inject(IObjectResolver resolver) => resolver.Inject(this);

        /// <summary>
        /// Called when the ability is initiliazed.
        /// </summary>
        public abstract void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker);

        /// <summary>
        /// Called when the ability is activated / used.
        /// </summary>
        public abstract void Activate(bool holding);

        /// <summary>
        /// Called when the ability finished it's duration, is disabled while active, or instantly if it has a duration of zero.
        /// </summary>
        public virtual void Deactivate() { }

        /// <summary>
        /// Called when something tries to activate the ability.
        /// </summary>
        public abstract bool CanActivate();

        /// <summary>
        /// Called when something tries to upgrade the ability.
        /// </summary>
        public abstract bool CanUpgrade();

        /// <summary>
        /// Called when the ability is upgraded.
        /// </summary>
        public virtual void Upgrade(int levels) { }

        /// <summary>
        /// Called when an ability is destroyed.
        /// </summary>
        public virtual void Destroy() { }
    }
}