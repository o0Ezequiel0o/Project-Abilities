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

        private EntityOwnership owner;
        private List<EntityOwnership> owned;

        public void SetOwner(EntityOwnership owner)
        {
            if (owner == null || owner == this || this.owner == owner) return;

            this.owner = owner;
            owner.AddOwned(this);
        }

        private void AddOwned(EntityOwnership entity)
        {
            EnsureListInitialized();
            if (!owned.Contains(entity))
            {
                owned.Add(entity);
            }
        }

        private void OnDestroy()
        {
            if (owner == null) return;
            owner.owned?.Remove(this);
        }

        private void EnsureListInitialized()
        {
            owned ??= new List<EntityOwnership>();
        }
    }
}