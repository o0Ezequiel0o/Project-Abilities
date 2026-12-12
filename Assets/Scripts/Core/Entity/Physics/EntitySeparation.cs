using UnityEngine;
using VContainer;

namespace Zeke.Entities
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EntityPhysics), typeof(EntityMove))]
    public class EntitySeparation : MonoBehaviour
    {
        [SerializeField] private EntityPhysics physics;
        [SerializeField] private EntityMove entityMove;

        [Space]

        [Min(0f), SerializeField] private float separationDistance = 0.6f;
        [Min(0f), SerializeField] private float separationForce = 1f;

        public float SeparationDistance => separationDistance;
        public float SeparationForce => separationForce;

        public EntityPhysics Physics => physics;
        public EntityMove EntityMove => entityMove;

        public Transform CachedTransform { get; private set; }

        public int BucketIndex { get; set; } = -1;

        private EntitySeparationController controller;

        [Inject]
        public void Construct(EntitySeparationController controller)
        {
            this.controller = controller;
        }

        private void Awake()
        {
            CachedTransform = transform;
        }

        private void Start()
        {
            TryRegister();
        }

        private void OnEnable()
        {
            if (didStart)
            {
                TryRegister();
            }
        }

        private void OnDisable()
        {
            if (controller == null) return;
            controller.Unregister(this);
        }

        private void TryRegister()
        {
            BucketIndex = controller.Register(this);
        }
    }
}