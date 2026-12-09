using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using Zeke.Abilities.Modules;
using Zeke.Stats;

namespace Zeke.Abilities
{
    [CreateAssetMenu(fileName = "New Ability", menuName = "ScriptableObjects/Ability/Create Ability", order = 1)]
    public class AbilityData : ScriptableObject
    {
        [field: Header("Display")]
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public string Name { get; private set; }

        [field: SerializeField, TextArea(6, 6)] public string Description { get; private set; }
        [field: SerializeField] public LocalizedString LocalizedDescription { get; private set; }

        [field: Header("Toggling")]
        [field: SerializeField] public bool CanManuallyDeactivate { get; private set; }
        [field: SerializeField] public bool CanHold { get; private set; }

        [Header("Casting")]
        [SerializeField] private Stat cooldownTime = new Stat(5f, 0f, 0f, float.PositiveInfinity);
        [SerializeField] private Stat duration = new Stat(0f, 0f, 0f, float.PositiveInfinity);
        [SerializeField] private Stat charges = new Stat(1f, 0f, 1f, float.PositiveInfinity);

        [Header("Modules")]
        [SerializeReferenceDropdown, SerializeReference]
        private List<AbilityModuleData> modules = new List<AbilityModuleData>
        {
            new RechargeData(),
            new BaseCastCooldownData()
        };

        public IReadOnlyList<AbilityModuleData> Modules => modules;

        public float CooldownTime => cooldownTime.Value;

        public void PopulateTokens(Dictionary<string, object> tokens)
        {
            tokens["cooldownTime"] = cooldownTime;
            tokens["duration"] = duration;
            tokens["charges"] = charges;
        }

        public string BuildDescription()
        {
            Dictionary<string, object> tokens = new Dictionary<string, object>();

            PopulateTokens(tokens);

            if (modules == null || modules.Count == 0)
            {
                return LocalizedDescription.GetLocalizedString();
            }

            Dictionary<string, int> keyCounts = new Dictionary<string, int>();

            foreach (AbilityModuleData module in modules)
            {
                if (module == null) continue;

                Dictionary<string, object> moduleTokens = new Dictionary<string, object>();
                module.PopulateTokens(moduleTokens);

                string prefix = GetModuleTokenPrefix(module, keyCounts);
                tokens[prefix] = moduleTokens;
            }

            return LocalizedDescription.GetLocalizedString(tokens);
        }

        public string GetModuleTokenPrefix(AbilityModuleData module, Dictionary<string, int> keyCounts)
        {
            keyCounts.TryGetValue(module.Key, out int count);
            keyCounts[module.Key] = count + 1;

            return count == 0 ? module.Key : $"{module.Key}{count}";
        }

        public Ability CreateModularAbility(AbilityController controller, Transform spawn, GameObject source, AbilityType type)
        {
            Ability modularAbility = new Ability(source, this, controller, spawn, type, cooldownTime, duration, charges);

            for (int i = 0; i < modules.Count; i++)
            {
                modularAbility.AddModule(modules[i].CreateModule());
            }

            return modularAbility;
        }
    }
}