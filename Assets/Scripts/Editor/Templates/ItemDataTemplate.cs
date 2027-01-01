using UnityEngine;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "__DISPLAY_NAME__", menuName = "Item/Items/__BASE_NAME__", order = 1)]
    internal sealed class __DATA_CLASS__ : ItemData
    {
        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new __RUNTIME_CLASS__(this, source);
        }
    }
}