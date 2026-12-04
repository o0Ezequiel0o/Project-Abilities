using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Zeke.UI;

namespace Zeke.InteractionSystem.UI
{
    public class InteractableTooltipScreenLoader : MonoBehaviour
    {
        [SerializeField] private UIWindow window;

        private InteractionHandler interactionHandler;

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

        private void UpdateInterface(LocalPlayer newPlayer)
        {
            bool playerHasRequiredComponents = newPlayer.TryGetComponent(out interactionHandler);

            if (!playerHasRequiredComponents) return;

            interactionHandler.OnInteractableSelected += OnInteractableSelected;
            interactionHandler.OnInteractableUnselected += OnInteractableUnselected;
        }

        private void OnInteractableSelected(GameObject interactable)
        {
            if (interactable.TryGetComponent(out IInteractableTooltipRenderer renderer))
            {
                UpdateWindowDisplay(renderer);
                window.SetGraphicVisibility(true);
            }
            else if (window.IsVisible)
            {
                window.SetGraphicVisibility(false);
            }
        }

        private void OnInteractableUnselected(GameObject interactable)
        {
            window.SetGraphicVisibility(false);
        }

        private void UpdateWindowDisplay(IInteractableTooltipRenderer renderer)
        {
            window.TryGetElement<TextMeshProUGUI>("Name").SetText(renderer.Name);
            window.TryGetElement<TextMeshProUGUI>("Cost").SetText(renderer.Cost);

            window.TryGetElement<Image>("Icon").sprite = renderer.Icon;
        }
    }
}