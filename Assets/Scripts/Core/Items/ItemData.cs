using UnityEngine;
using UnityEngine.Localization;

namespace Zeke.Items
{
    public abstract class ItemData : ScriptableObject, IProcSource
    {
        [Space]

        [SerializeField] private ItemSettings settings;
        [SerializeField] private ItemDrop worldPrefab;

        [field: Space]

        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public Sprite Outline { get; private set; }

        [field: Space]

        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField, TextArea(3, 10)] public string Description { get; private set; } //TODO: make private
        [field: SerializeField] public LocalizedString LocalizedDescription { get; private set; }
        [field: SerializeField] public ItemRarity Rarity { get; private set; }

        [field: Space]

        [field: SerializeField] public int ProcPriority { get; private set; } = 0;

        public abstract Item CreateItem(ItemHandler itemHandler, GameObject source);

        public virtual string GetLocalizedDescription
        {
            get
            {
                if (LocalizedDescription == null || LocalizedDescription.IsEmpty)
                    return Description;

                return LocalizedDescription.GetLocalizedString();
            }
        }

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