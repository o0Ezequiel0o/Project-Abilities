using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Zeke.Abilities.Modules
{
    public class AlternatingCast : AbilityModule, IModuleTicker, IActiveTickableModule, IInactiveTickableModule, ILateTickableModule
    {
        private readonly AlternatingCastData data;
        private readonly List<AbilityModule> modules;

        private List<IActiveTickableModule>[] activeByChild;
        private List<IInactiveTickableModule>[] inactiveByChild;
        private List<ILateTickableModule>[] lateByChild;

        private int initializingIndex;
        private int selectedIndex;

        private AbilityModule selectedModule;

        private int indexTravelDirection = 1;
        private int currentIndex = 0;

        public AlternatingCast(AlternatingCastData data, List<AbilityModule> modules)
        {
            this.data = data;
            this.modules = modules;
        }

        public override void Inject(IObjectResolver resolver)
        {
            base.Inject(resolver);
            for (int i = 0; i < modules.Count; i++) modules[i]?.Inject(resolver);
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            activeByChild = new List<IActiveTickableModule>[modules.Count];
            inactiveByChild = new List<IInactiveTickableModule>[modules.Count];
            lateByChild = new List<ILateTickableModule>[modules.Count];

            for (int i = 0; i < modules.Count; i++)
            {
                initializingIndex = i;
                modules[i]?.OnInitialization(controller, spawn, source, ability, this);
            }

            if (HasAny(activeByChild)) ticker.RegisterActiveTickable(this);
            if (HasAny(inactiveByChild)) ticker.RegisterInactiveTickable(this);
            if (HasAny(lateByChild)) ticker.RegisterLateTickable(this);

            if (modules.Count > 0)
            {
                selectedIndex = 0;
                selectedModule = modules[0];
            }
        }

        public void RegisterActiveTickable(IActiveTickableModule module)
        {
            activeByChild[initializingIndex] ??= new List<IActiveTickableModule>();
            activeByChild[initializingIndex].Add(module);
        }

        public void RegisterInactiveTickable(IInactiveTickableModule module)
        {
            inactiveByChild[initializingIndex] ??= new List<IInactiveTickableModule>();
            inactiveByChild[initializingIndex].Add(module);
        }

        public void RegisterLateTickable(ILateTickableModule module)
        {
            lateByChild[initializingIndex] ??= new List<ILateTickableModule>();
            lateByChild[initializingIndex].Add(module);
        }

        public override void Activate(bool holding)
        {
            if (modules.Count == 0) return;

            if (modules.Count == 1)
            {
                selectedIndex = 0;
                selectedModule = modules[0];
                selectedModule?.Activate(holding);
                return;
            }

            if (currentIndex < 0) OnIndexReachedZero();
            if (currentIndex >= modules.Count) OnIndexReachedCount();

            selectedIndex = currentIndex;
            selectedModule = modules[selectedIndex];
            selectedModule?.Activate(holding);

            currentIndex += indexTravelDirection;
        }

        public override void Deactivate() => selectedModule?.Deactivate();
        public override bool CanActivate() => selectedModule == null || selectedModule.CanActivate();
        public override bool CanUpgrade() => selectedModule == null || selectedModule.CanUpgrade();

        public void UpdateActive()
        {
            var list = activeByChild[selectedIndex];
            if (list == null) return;
            for (int i = 0; i < list.Count; i++) list[i].UpdateActive();
        }

        public void UpdateInactive()
        {
            var list = inactiveByChild[selectedIndex];
            if (list == null) return;
            for (int i = 0; i < list.Count; i++) list[i].UpdateInactive();
        }

        public void LateUpdate()
        {
            var list = lateByChild[selectedIndex];
            if (list == null) return;
            for (int i = 0; i < list.Count; i++) list[i].LateUpdate();
        }

        public override void Upgrade(int levels)
        {
            for (int i = 0; i < modules.Count; i++) modules[i]?.Upgrade(levels);
        }

        public override void Destroy()
        {
            for (int i = 0; i < modules.Count; i++) modules[i]?.Destroy();
        }

        private static bool HasAny<T>(List<T>[] lists)
        {
            for (int i = 0; i < lists.Length; i++)
            {
                if (lists[i] != null && lists[i].Count > 0)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnIndexReachedZero()
        {
            if (data.TravelType == TravelType.Alternating && indexTravelDirection == -1)
            {
                indexTravelDirection = 1;
                currentIndex += 2;
            }
        }

        private void OnIndexReachedCount()
        {
            if (data.TravelType == TravelType.Alternating)
            {
                if (indexTravelDirection == 1)
                {
                    indexTravelDirection = -1;
                    currentIndex -= 2;
                }
            }
            else
            {
                currentIndex = 0;
            }
        }

        public enum TravelType { Ascending, Alternating }
    }
}