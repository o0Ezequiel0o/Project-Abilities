using UnityEngine;
using VContainer;

namespace Zeke.StatusEffects.UI
{
    public class StatusEffectScreenLoader : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private StatusEffectInterface window;

        private StatusEffectHandler statusEffectHandler;

        private Run run;

        [Inject]
        public void Construct(Run run)
        {
            this.run = run;
            run.OnPlayerAdded += OnPlayerAdded;
        }

        private void OnPlayerAdded(Player newPlayer)
        {
            run.OnPlayerAdded -= OnPlayerAdded;

            bool playerHasRequiredComponents = newPlayer.TryGetComponent(out statusEffectHandler);

            if (!playerHasRequiredComponents) return;

            SubscribeToEvents();
            LoadInterfaceData();
        }

        private void SubscribeToEvents()
        {
            statusEffectHandler.onEffectApplied.Subscribe(window.AddStatusEffectSlot);
            statusEffectHandler.onEffectRemoved.Subscribe(window.RemoveStatusEffectSlot);

            statusEffectHandler.onStacksApplied.Subscribe(window.UpdateStatusEffectSlot);
            statusEffectHandler.onStacksRemoved.Subscribe(window.UpdateStatusEffectSlot);
        }

        private void LoadInterfaceData()
        {
            window.LoadData(statusEffectHandler.StatusEffects);
        }
    }
}