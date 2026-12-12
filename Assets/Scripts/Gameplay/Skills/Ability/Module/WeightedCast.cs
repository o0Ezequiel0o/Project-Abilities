using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Zeke.Abilities.Modules
{
    public class WeightedCast : AbilityModule, IModuleTicker, IActiveTickableModule, IInactiveTickableModule, ILateTickableModule
    {
        private readonly WeightedCastData data;
        private readonly List<ModuleInfo> choices;

        private List<IActiveTickableModule>[] activeByChoice;
        private List<IInactiveTickableModule>[] inactiveByChoice;
        private List<ILateTickableModule>[] lateByChoice;

        private int initializingIndex;
        private int selectedIndex = -1;
        private AbilityModule selectedModule;

        public WeightedCast(WeightedCastData data, List<ModuleInfo> choices)
        {
            this.data = data;
            this.choices = choices;
        }

        public override void Inject(IObjectResolver resolver)
        {
            base.Inject(resolver);

            for (int i = 0; i < choices.Count; i++)
            {
                choices[i].module?.Inject(resolver);
            }
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            activeByChoice = new List<IActiveTickableModule>[choices.Count];
            inactiveByChoice = new List<IInactiveTickableModule>[choices.Count];
            lateByChoice = new List<ILateTickableModule>[choices.Count];

            for (int i = 0; i < choices.Count; i++)
            {
                initializingIndex = i;
                choices[i].module?.OnInitialization(controller, spawn, source, ability, this);
            }

            if (HasAny(activeByChoice)) ticker.RegisterActiveTickable(this);
            if (HasAny(inactiveByChoice)) ticker.RegisterInactiveTickable(this);
            if (HasAny(lateByChoice)) ticker.RegisterLateTickable(this);
        }

        public void RegisterActiveTickable(IActiveTickableModule module)
        {
            activeByChoice[initializingIndex] ??= new List<IActiveTickableModule>();
            activeByChoice[initializingIndex].Add(module);
        }

        public void RegisterInactiveTickable(IInactiveTickableModule module)
        {
            inactiveByChoice[initializingIndex] ??= new List<IInactiveTickableModule>();
            inactiveByChoice[initializingIndex].Add(module);
        }

        public void RegisterLateTickable(ILateTickableModule module)
        {
            lateByChoice[initializingIndex] ??= new List<ILateTickableModule>();
            lateByChoice[initializingIndex].Add(module);
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            if (choices.Count == 0) return;

            selectedIndex = SelectIndex();
            selectedModule = selectedIndex >= 0 ? choices[selectedIndex].module : null;
            selectedModule?.Activate(holding);
        }

        public override void Deactivate()
        {
            selectedModule?.Deactivate();
            selectedModule = null;
            selectedIndex = -1;
        }

        public void UpdateActive()
        {
            if (selectedIndex < 0) return;
            var list = activeByChoice[selectedIndex];
            if (list == null) return;
            for (int i = 0; i < list.Count; i++) list[i].UpdateActive();
        }

        public void UpdateInactive()
        {
            if (selectedIndex < 0) return;
            var list = inactiveByChoice[selectedIndex];
            if (list == null) return;
            for (int i = 0; i < list.Count; i++) list[i].UpdateInactive();
        }

        public void LateUpdate()
        {
            if (selectedIndex < 0) return;
            var list = lateByChoice[selectedIndex];
            if (list == null) return;
            for (int i = 0; i < list.Count; i++) list[i].LateUpdate();
        }

        public override void Upgrade(int levels)
        {
            for (int i = 0; i < choices.Count; i++)
            {
                choices[i].module?.Upgrade(levels);
            }
        }

        public override void Destroy()
        {
            for (int i = 0; i < choices.Count; i++)
            {
                choices[i].module?.Destroy();
            }
        }

        private int SelectIndex()
        {
            ModuleInfo selected = WeightedSelect.SelectElement(choices);

            for (int i = 0; i < choices.Count; i++)
            {
                if (ReferenceEquals(choices[i].module, selected.module)) return i;
            }
            return -1;
        }

        private static bool HasAny<T>(List<T>[] lists)
        {
            for (int i = 0; i < lists.Length; i++)
            {
                if (lists[i] != null && lists[i].Count > 0) return true;
            }
            return false;
        }

        public readonly struct ModuleInfo : IWeighted
        {
            public readonly int Weight => weight;

            public readonly int weight;
            public readonly AbilityModule module;

            public ModuleInfo(int weight, AbilityModule module)
            {
                this.weight = weight;
                this.module = module;
            }
        }
    }
}