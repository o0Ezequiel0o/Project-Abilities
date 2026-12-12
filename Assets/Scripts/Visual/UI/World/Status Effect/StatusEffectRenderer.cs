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

        private Transform interfaceTransform;

        [Inject]
        public void Construct(StatusEffectRendererPool rendererPool)
        {
            this.rendererPool = rendererPool;
        }

        private void Awake()
        {
            statusEffectHandler = GetComponent<StatusEffectHandler>();
            if (follow == null) follow = transform;
        }

        private void Start()
        {
            interfaceInstance = rendererPool.Get();
            interfaceTransform = interfaceInstance.transform;

            SubscribeToEvents();
            LoadInterfaceData();

            UpdateInterfaceRequiredState();
        }

        private void OnDestroy()
        {
            if (interfaceInstance != null && rendererPool != null)
            {
                UnsubscribeFromEvents();
                rendererPool.StaggeredDisableAndReturn(interfaceInstance);

                interfaceInstance = null;
                interfaceTransform = null;
            }
        }

        private void LateUpdate()
        {
            interfaceTransform.position = follow.position + offset;
        }

        private void SubscribeToEvents()
        {
            statusEffectHandler.onEffectApplied.Subscribe(interfaceInstance.AddStatusEffectSlot);
            statusEffectHandler.onEffectRemoved.Subscribe(interfaceInstance.RemoveStatusEffectSlot);

            statusEffectHandler.onStacksApplied.Subscribe(interfaceInstance.UpdateStatusEffectSlot);
            statusEffectHandler.onStacksRemoved.Subscribe(interfaceInstance.UpdateStatusEffectSlot);

            statusEffectHandler.onEffectApplied.Subscribe(UpdateInterfaceRequiredState);
            statusEffectHandler.onEffectRemoved.Subscribe(UpdateInterfaceRequiredState);
        }

        private void UnsubscribeFromEvents()
        {
            statusEffectHandler.onEffectApplied.Unsubscribe(interfaceInstance.AddStatusEffectSlot);
            statusEffectHandler.onEffectRemoved.Unsubscribe(interfaceInstance.RemoveStatusEffectSlot);

            statusEffectHandler.onStacksApplied.Unsubscribe(interfaceInstance.UpdateStatusEffectSlot);
            statusEffectHandler.onStacksRemoved.Unsubscribe(interfaceInstance.UpdateStatusEffectSlot);

            statusEffectHandler.onEffectApplied.Unsubscribe(UpdateInterfaceRequiredState);
            statusEffectHandler.onEffectRemoved.Unsubscribe(UpdateInterfaceRequiredState);
        }

        private void LoadInterfaceData()
        {
            interfaceInstance.LoadData(statusEffectHandler.StatusEffects);
        }

        private void UpdateInterfaceRequiredState(StatusEffect _) => UpdateInterfaceRequiredState();

        private void UpdateInterfaceRequiredState()
        {
            if (statusEffectHandler.StatusEffects.Count == 0)
            {
                enabled = false;
                interfaceInstance.gameObject.SetActive(false);
            }
            else if (!enabled)
            {
                enabled = true;
                interfaceTransform.position = follow.position + offset;
                interfaceInstance.gameObject.SetActive(true);
            }
        }
    }
}