using UnityEngine;
using Zeke.UI;

namespace Zeke.Items.UI
{
    public class AutoScrollItemInterface : AutoScrollList
    {
        [SerializeField] private ItemsHUDInterface itemsInterface;

        [Space]

        [SerializeField] private float stopMovementTime = 1f;

        protected override float CurrentScrollSpeed
        {
            get
            {
                if (timer <= 0f)
                {
                    return scrollSpeed;
                }

                return 0f;
            }
        }

        private float timer = 0f;

        protected override void Reset()
        {
            base.Reset();

            itemsInterface = GetComponentInChildren<ItemsHUDInterface>();
        }

        private void OnEnable()
        {
            itemsInterface.OnItemModified += OnItemModified;
        }

        private void OnDisable()
        {
            itemsInterface.OnItemModified -= OnItemModified;
        }

        protected override void Update()
        {
            base.Update();
            timer -= Time.deltaTime;
        }

        private void OnItemModified(UIWindow window)
        {
            timer = stopMovementTime;
        }
    }
}