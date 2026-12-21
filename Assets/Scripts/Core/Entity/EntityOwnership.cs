using UnityEngine;

namespace Zeke.Entities
{
    public class EntityOwnership : MonoBehaviour
    {
        public GameObject Owner => owner;

        private GameObject owner;

        public void SetOwner(GameObject owner)
        {
            this.owner = owner;
        }
    }
}