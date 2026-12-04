using UnityEngine;
using VContainer;

namespace Zeke.StatusEffects.UI
{
    public class StatusEffectScreenLoader : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private StatusEffectInterface window;

        private IPlayerProvider playerProvider;

        [Inject]
        public void Construct(IPlayerProvider playerProvider)
        {
            this.playerProvider = playerProvider;
        }

        private void Start()
        {
            playerProvider.OnLocalPlayerSpawned += UpdateInterface;

            if (playerProvider.LocalPlayer != null)
            {
                UpdateInterface(playerProvider.LocalPlayer);
            }
        }

        private void UpdateInterface(LocalPlayer localPlayer)
        {
            StatusEffectHandler handler = localPlayer.GetComponent<StatusEffectHandler>();

            SubscribeToEvents(handler);
            LoadInterfaceData(handler);
        }

        private void SubscribeToEvents(StatusEffectHandler handler)
        {
            handler.onEffectApplied.Subscribe(window.AddStatusEffectSlot);
            handler.onEffectRemoved.Subscribe(window.RemoveStatusEffectSlot);

            handler.onStacksApplied.Subscribe(window.UpdateStatusEffectSlot);
            handler.onStacksRemoved.Subscribe(window.UpdateStatusEffectSlot);
        }

        private void LoadInterfaceData(StatusEffectHandler handler)
        {
            window.LoadData(handler.StatusEffects);
        }
    }
}