using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Items
{
    public class ItemRegistry : MonoBehaviour
    {
        private readonly List<ItemData> items = new List<ItemData>();
        private readonly Dictionary<ItemRarity, List<ItemData>> sortedItems = new Dictionary<ItemRarity, List<ItemData>>()
        {
            { ItemRarity.Common, new List<ItemData>() },
            { ItemRarity.Rare, new List<ItemData>() },
            { ItemRarity.Epic, new List<ItemData>() },
            { ItemRarity.Legendary, new List<ItemData>() },
        };

        public IReadOnlyList<ItemData> Items => items;

        public void Add(List<ItemData> itemList)
        {
            for (int i = 0; i < itemList.Count; i++)
            {
                Add(itemList[i]);
            }
        }

        public void Add(ItemData item)
        {
            if (item == null)
            {
                throw new System.Exception("Item cannot be null");
            }

            List<ItemData> itemsOfRarity = sortedItems[item.Rarity];

            if (itemsOfRarity.Contains(item))
            {
                throw new System.Exception($"Duplicate item key in {sortedItems}: {item} ({item.Name})");
            }

            itemsOfRarity.Add(item);
            items.Add(item);
        }

        public void Remove(List<ItemData> itemList)
        {
            for (int i = 0; i < itemList.Count; i++)
            {
                Remove(itemList[i]);
            }
        }

        public void Remove(ItemData item)
        {
            if (item == null)
            {
                throw new System.Exception("Item cannot be null");
            }

            sortedItems[item.Rarity].Remove(item);
            items.Remove(item);
        }
    }
}