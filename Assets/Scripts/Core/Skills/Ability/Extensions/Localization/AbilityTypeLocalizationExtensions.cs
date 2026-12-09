using UnityEngine.Localization.Settings;

namespace Zeke.Abilities.Localization
{
    public static class AbilityTypeExtensions
    {
        public static string GetLocalizedName(this AbilityType abilityType)
        {
            return LocalizationSettings.StringDatabase.GetLocalizedString("Abilities", $"ability.type.{abilityType.ToString().ToLower()}");
        }
    }
}