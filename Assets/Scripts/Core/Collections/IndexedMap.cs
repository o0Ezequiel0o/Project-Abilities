using System.Collections;
using System.Collections.Generic;

namespace Zeke.Collections
{
    public class IndexedMap<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        private readonly List<KeyValuePair<TKey, TValue>> list;
        private readonly HashSet<TKey> keys;

        public int Count => list.Count;

        public KeyValuePair<TKey, TValue> this[int index] => list[index];

        public IndexedMap(int capacity = 16)
        {
            list = new List<KeyValuePair<TKey, TValue>>(capacity);
            keys = new HashSet<TKey>(capacity);
        }

        public bool Contains(TKey key)
        {
            return keys.Contains(key);
        }

        public bool Add(TKey key, TValue value)
        {
            if (!keys.Add(key))
            {
                return false;
            }

            list.Add(new KeyValuePair<TKey, TValue>(key, value));
            return true;
        }

        public void RemoveAt(int index)
        {
            int lastIndex = list.Count - 1;
            TKey removedKey = list[index].Key;

            if (index != lastIndex)
            {
                list[index] = list[lastIndex];
            }

            list.RemoveAt(lastIndex);
            keys.Remove(removedKey);
        }

        public bool Remove(TKey key)
        {
            if (!keys.Remove(key))
            {
                return false;
            }

            int lastIndex = list.Count - 1;
            for (int i = 0; i <= lastIndex; i++)
            {
                if (EqualityComparer<TKey>.Default.Equals(list[i].Key, key))
                {
                    if (i != lastIndex)
                    {
                        list[i] = list[lastIndex];
                    }

                    list.RemoveAt(lastIndex);
                    break;
                }
            }

            return true;
        }

        public bool TryGetValueByIndex(int index, out TValue value)
        {
            if ((uint)index < (uint)list.Count)
            {
                value = list[index].Value;
                return true;
            }

            value = default;
            return false;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (keys.Contains(key))
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (EqualityComparer<TKey>.Default.Equals(list[i].Key, key))
                    {
                        value = list[i].Value;
                        return true;
                    }
                }
            }

            value = default;
            return false;
        }

        public bool TryGetValueByIndex(int index, out TKey key, out TValue value)
        {
            if ((uint)index < (uint)list.Count)
            {
                KeyValuePair<TKey, TValue> entry = list[index];
                key = entry.Key;
                value = entry.Value;
                return true;
            }

            key = default;
            value = default;
            return false;
        }

        public void Clear()
        {
            list.Clear();
            keys.Clear();
        }

        public List<KeyValuePair<TKey, TValue>>.Enumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}