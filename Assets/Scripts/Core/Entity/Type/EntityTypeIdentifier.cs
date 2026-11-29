using UnityEngine;

namespace Zeke.Entities
{
    public class EntityTypeIdentifier : MonoBehaviour
    {
        [SerializeField] private EntityType type;

        public EntityType Type => type;
    }
}