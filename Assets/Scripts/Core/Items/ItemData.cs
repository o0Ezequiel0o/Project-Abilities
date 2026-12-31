using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Search;

namespace Zeke.Items
{
    public abstract class ItemData : ScriptableObject, IProcSource
    {
        [Space]

        [SerializeField] private ItemSettings settings;

        [SearchContext($"p: t:{nameof(ItemDrop)}", "asset", SearchViewFlags.GridView)]
        [SerializeField] private ItemDrop worldPrefab;

        [field: Space]

        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public Sprite Outline { get; private set; }

        [field: Space]

        [SerializeField] protected LocalizedString itemName;
        [SerializeField] protected LocalizedString description;
        [field: SerializeField] public ItemRarity Rarity { get; private set; }

        [field: Space]

        [field: SerializeField] public int ProcPriority { get; private set; } = 0;

        public string Name => itemName.GetLocalizedString();

        public abstract string Description { get; }

        public abstract Item CreateItem(GameObject source);

        public virtual string GetDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{stacks}</style> stacks: " + $"{GenerateDetailedStatDescription(stacks)}";
        }

        protected abstract string GenerateDetailedStatDescription(int stacks);

        public GameObject CreateInWorld(Vector3 position, Quaternion rotation)
        {
            if (worldPrefab == null)
            {
                Debug.LogError("ItemData does not have a world prefab", this);
            }

            ItemDrop itemDrop = Instantiate(worldPrefab, position, rotation);
            itemDrop.LoadItemData(this);
            itemDrop.name = Name;

            return itemDrop.gameObject;
        }
    }
}