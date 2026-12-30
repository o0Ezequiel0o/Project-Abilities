using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Entities
{
    public class EntityOwnership : MonoBehaviour
    {
        public GameObject Owner
        {
            get
            {
                return owner == null ? null : owner.gameObject;
            }
        }

        public IReadOnlyList<EntityOwnership> Owned
        {
            get
            {
                EnsureListInitialized();
                return owned;
            }
        }

        public event Action<EntityOwnership> OwnedChanged;

        private EntityOwnership owner;
        private List<EntityOwnership> owned;

        public void SetOwner(EntityOwnership newOwner)
        {
            if (newOwner == null || newOwner == this || owner == newOwner) return;

            if (owner != null)
            {
                EntityOwnership previousOwner = owner;
                owner = null;
                previousOwner.RemoveOwned(this);
            }

            owner = newOwner;
            newOwner.AddOwned(this);
        }

        public bool HasOwner(EntityOwnership target)
        {
            if (target == null) return false;

            EntityOwnership currentOwner = owner;

            while (currentOwner != null)
            {
                if (currentOwner == target)
                {
                    return true;
                }
                else
                {
                    currentOwner = currentOwner.owner;
                }
            }

            return false;
        }

        private void AddOwned(EntityOwnership entity)
        {
            EnsureListInitialized();
            if (!owned.Contains(entity))
            {
                owned.Add(entity);
                OwnedChanged?.Invoke(entity);
            }
        }

        private void RemoveOwned(EntityOwnership entity)
        {
            if (owned != null && owned.Remove(entity))
            {
                OwnedChanged?.Invoke(entity);
            }
        }

        private void OnDestroy()
        {
            if (owner == null) return;

            EntityOwnership previousOwner = owner;
            owner = null;
            previousOwner.RemoveOwned(this);
        }

        private void EnsureListInitialized()
        {
            owned ??= new List<EntityOwnership>();
        }
    }
}