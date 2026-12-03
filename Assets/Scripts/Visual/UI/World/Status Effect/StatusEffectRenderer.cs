using UnityEngine;
using VContainer;

namespace Zeke.StatusEffects.UI
{
    [RequireComponent(typeof(StatusEffectHandler))]
    public class StatusEffectRenderer : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Transform follow;
        [SerializeField] private Vector3 offset;

        private StatusEffectInterface interfaceInstance;
        private StatusEffectHandler statusEffectHandler;

        private StatusEffectRendererPool rendererPool;

        [Inject]
        public void Construct(StatusEffectRendererPool rendererPool)
        {
            this.rendererPool = rendererPool;
        }

        private void Awake()
        {
            statusEffectHandler = GetComponent<StatusEffectHandler>();
        }

        private void Start()
        {
            interfaceInstance = rendererPool.Get();

            SubscribeToEvents();
            LoadInterfaceData();

            interfaceInstance.gameObject.SetActive(true);
        }

        private void OnEnable()
        {
            if (didStart)
            {
                interfaceInstance = rendererPool.Get();

                SubscribeToEvents();
                LoadInterfaceData();

                interfaceInstance.gameObject.SetActive(true);
            }
        }

        private void OnDisable()
        {
            if (interfaceInstance != null && rendererPool != null)
            {
                UnsubscribeFromEvents();
                rendererPool.StaggeredDisableAndReturn(interfaceInstance);

                interfaceInstance = null;
            }
        }

        private void OnDestroy()
        {
            if (interfaceInstance != null && rendererPool != null)
            {
                UnsubscribeFromEvents();
                rendererPool.StaggeredDisableAndReturn(interfaceInstance);

                interfaceInstance = null;
            }
        }

        private void LateUpdate()
        {
            interfaceInstance.transform.position = transform.position + offset;
        }

        private void SubscribeToEvents()
        {
            statusEffectHandler.onEffectApplied.Subscribe(interfaceInstance.AddStatusEffectSlot);
            statusEffectHandler.onEffectRemoved.Subscribe(interfaceInstance.RemoveStatusEffectSlot);

            statusEffectHandler.onStacksApplied.Subscribe(interfaceInstance.UpdateStatusEffectSlot);
            statusEffectHandler.onStacksRemoved.Subscribe(interfaceInstance.UpdateStatusEffectSlot);
        }

        private void UnsubscribeFromEvents()
        {
            statusEffectHandler.onEffectApplied.Unsubscribe(interfaceInstance.AddStatusEffectSlot);
            statusEffectHandler.onEffectRemoved.Unsubscribe(interfaceInstance.RemoveStatusEffectSlot);

            statusEffectHandler.onStacksApplied.Unsubscribe(interfaceInstance.UpdateStatusEffectSlot);
            statusEffectHandler.onStacksRemoved.Unsubscribe(interfaceInstance.UpdateStatusEffectSlot);
        }

        private void LoadInterfaceData()
        {
            interfaceInstance.LoadData(statusEffectHandler.StatusEffects);
        }
    }
}