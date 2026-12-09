using UnityEngine.Localization.Settings;

namespace Zeke.Items.Localization
{
    public static class ItemRarityExtensions
    {
        public static string GetLocalizedName(this ItemRarity itemRarity)
        {
            return LocalizationSettings.StringDatabase.GetLocalizedString("Items", $"item.rarity.{itemRarity.ToString().ToLower()}");
        }
    }
}