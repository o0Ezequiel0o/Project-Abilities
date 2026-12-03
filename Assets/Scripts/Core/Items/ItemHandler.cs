using System.Collections.Generic;
using UnityEngine;
using System;
using Zeke.Stats;
using VContainer;

namespace Zeke.Items
{
    public class ItemHandler : MonoBehaviour
    {
        [Header("Dependency")]
        [SerializeField] private ItemSettings itemSettings;

        [field: Header("Settings")]
        [field: SerializeField] public Stat Luck { get; private set; } = new Stat(0f, 0f, float.NegativeInfinity, float.PositiveInfinity);

        public List<Item> Items => items;
        public List<ItemData> ItemsData => itemsData;

        public event Action<ItemData> OnItemAdded;
        public event Action<ItemData> OnItemRemoved;

        public event Action<ItemStackUpdate> OnStacksAdded;
        public event Action<ItemStackUpdate> OnStacksRemoved;

        private readonly List<Item> items = new List<Item>();
        private readonly List<ItemData> itemsData = new List<ItemData>();

        private readonly Dictionary<ItemData, object> storedItemData = new Dictionary<ItemData, object>();

        private IObjectResolver resolver;

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public void AddItems(List<ItemData> itemsData)
        {
            for (int i = 0; i < itemsData.Count; i++)
            {
                AddItem(itemsData[i]);
            }
        }

        public void AddItems(List<Item> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                AddItem(items[i].Data);
            }
        }

        public void AddItem(ItemData itemData)
        {
            AddItem(itemData, 1);
        }

        public void AddItem(ItemData itemData, int stacks)
        {
            if (TryGetItem(itemData, out Item item))
            {
                AddItemStacks(item, stacks);
            }
            else
            {
                AddNewItem(itemData, stacks);
            }
        }

        public void RemoveItem(ItemData itemData)
        {
            RemoveItem(itemData, int.MaxValue);
        }

        public void RemoveItem(ItemData itemData, int stacks)
        {
            if (TryGetItem(itemData, out Item item))
            {
                RemoveItem(item, stacks);
            }
        }

        public void RemoveItems()
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                RemoveItem(items[i], int.MaxValue);
            }
        }

        public bool TryGetItem(ItemData itemData, out Item item)
        {
            item = null;

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Data == itemData)
                {
                    item = items[i];
                    return true;
                }
            }

            return false;
        }

        public void StoreData(ItemData itemData, object data)
        {
            storedItemData.Add(itemData, data);
        }

        public bool GetStoredData<T>(ItemData itemData, out T data)
        {
            data = default;

            if (storedItemData.TryGetValue(itemData, out object value))
            {
                data = (T)value;
                return true;
            }

            return false;
        }

        private void Update()
        {
            for (int i = 0; i < items.Count; i++)
            {
                items[i].OnUpdate();
            }
        }

        private void OnDestroy()
        {
            for (int i = 0; i < items.Count; i++)
            {
                items[i].OnRemoved();
            }
        }

        private void AddNewItem(ItemData itemData, int stacks)
        {
            if (stacks == 0) return;

            Item item = itemData.CreateItem(this, gameObject);

            items.Add(item);
            itemsData.Add(itemData);

            item.Inject(resolver);
            item.Initialize();

            OnItemAdded?.Invoke(itemData);
            AddItemStacks(item, stacks);
        }

        private void RemoveItem(Item item, int stacks)
        {
            RemoveItemStacks(item, stacks);

            if (item.stacks <= 0)
            {
                items.Remove(item);
                itemsData.Remove(item.Data);
                OnItemRemoved?.Invoke(item.Data);

                item.OnRemoved();
            }
        }

        private void AddItemStacks(Item item, int stacks)
        {
            if (stacks <= 0) return;

            item.stacks += stacks;
            item.OnStacksAdded(stacks);

            OnStacksAdded?.Invoke(new ItemStackUpdate(item.Data, item.stacks, stacks));
        }

        private void RemoveItemStacks(Item item, int stacks)
        {
            int maxStacks = Mathf.Min(stacks, item.stacks);

            if (maxStacks <= 0) return;

            item.stacks -= maxStacks;
            item.OnStacksRemoved(maxStacks);

            OnStacksRemoved?.Invoke(new ItemStackUpdate(item.Data, item.stacks, -maxStacks));
        }

        public readonly struct ItemStackUpdate
        {
            public readonly ItemData itemData;
            public readonly int stacks;
            public readonly int amount;

            public ItemStackUpdate(ItemData itemData, int stacks, int amount)
            {
                this.itemData = itemData;
                this.stacks = stacks;
                this.amount = amount;
            }
        }
    }
}