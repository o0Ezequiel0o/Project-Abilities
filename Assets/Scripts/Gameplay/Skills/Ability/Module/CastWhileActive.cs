using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    public class CastWhileActive : AbilityModule, IModuleTicker, IActiveTickableModule, ILateTickableModule
    {
        private readonly CastWhileActiveData data;
        private readonly Stat inactiveLength;
        private readonly Stat activeLength;
        private readonly AbilityModule module;

        private List<IActiveTickableModule> childActiveModules;
        private List<IInactiveTickableModule> childInactiveModules;
        private List<ILateTickableModule> childLateModules;

        private InternalLoopState loopState = InternalLoopState.Inactive;
        private float timer = 0f;

        public CastWhileActive(CastWhileActiveData data, Stat inactiveLength, Stat activeLength, AbilityModule module)
        {
            this.data = data;
            this.inactiveLength = inactiveLength;
            this.activeLength = activeLength;
            this.module = module;
        }

        public override void Inject(IObjectResolver resolver)
        {
            base.Inject(resolver);
            module.Inject(resolver);
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            module.OnInitialization(controller, spawn, source, ability, this);
            ticker.RegisterActiveTickable(this);

            if (childLateModules != null && childLateModules.Count > 0)
            {
                ticker.RegisterLateTickable(this);
            }
        }

        public void RegisterActiveTickable(IActiveTickableModule tickable)
        {
            childActiveModules ??= new List<IActiveTickableModule>();
            if (!childActiveModules.Contains(tickable)) childActiveModules.Add(tickable);
        }

        public void RegisterInactiveTickable(IInactiveTickableModule tickable)
        {
            childInactiveModules ??= new List<IInactiveTickableModule>();
            if (!childInactiveModules.Contains(tickable)) childInactiveModules.Add(tickable);
        }

        public void RegisterLateTickable(ILateTickableModule tickable)
        {
            childLateModules ??= new List<ILateTickableModule>();
            if (!childLateModules.Contains(tickable)) childLateModules.Add(tickable);
        }

        public override bool CanActivate() => module.CanActivate();
        public override bool CanUpgrade() => module.CanUpgrade();

        public override void Activate(bool holding)
        {
            loopState = data.StartState;
            timer = 0f;

            if (data.StartState == InternalLoopState.Active)
            {
                module.Activate(holding);
            }
        }

        public override void Deactivate()
        {
            if (loopState == InternalLoopState.Active)
            {
                module.Deactivate();
            }
            loopState = InternalLoopState.Inactive;
        }

        public void UpdateActive()
        {
            if (loopState == InternalLoopState.Inactive)
            {
                float oldTimerValue = timer;
                timer += Time.deltaTime;

                if (inactiveLength.Value > 0f && oldTimerValue <= 0f)
                {
                    TickChildInactive();
                }

                if (!module.CanActivate()) return;

                if (timer > inactiveLength.Value)
                {
                    module.Activate(false);

                    if (activeLength.Value <= 0f)
                    {
                        module.Deactivate();
                    }
                    else
                    {
                        loopState = InternalLoopState.Active;
                    }

                    timer = 0f;
                }
            }
            else
            {
                timer += Time.deltaTime;

                if (activeLength.Value > 0f)
                {
                    TickChildActive();
                }

                if (timer > activeLength.Value)
                {
                    module.Deactivate();

                    if (inactiveLength.Value <= 0f && activeLength.Value > 0f)
                    {
                        module.Activate(false);
                    }
                    else
                    {
                        loopState = InternalLoopState.Inactive;
                    }

                    timer = 0f;
                }
            }
        }

        public void LateUpdate()
        {
            if (childLateModules == null) return;
            for (int i = 0; i < childLateModules.Count; i++)
            {
                childLateModules[i].LateUpdate();
            }
        }

        private void TickChildActive()
        {
            if (childActiveModules == null) return;
            for (int i = 0; i < childActiveModules.Count; i++)
            {
                childActiveModules[i].UpdateActive();
            }
        }

        private void TickChildInactive()
        {
            if (childInactiveModules == null) return;
            for (int i = 0; i < childInactiveModules.Count; i++)
            {
                childInactiveModules[i].UpdateInactive();
            }
        }

        public override void Upgrade(int levels)
        {
            inactiveLength.Upgrade(levels);
            module.Upgrade(levels);
        }

        public override void Destroy()
        {
            module.Destroy();
        }

        public enum InternalLoopState
        {
            Active,
            Inactive
        }
    }
}