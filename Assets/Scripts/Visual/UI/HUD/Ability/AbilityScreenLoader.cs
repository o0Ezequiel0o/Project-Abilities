using UnityEngine;
using VContainer;

namespace Zeke.Abilities.UI
{
    public class AbilityScreenLoader : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private AbilityControllerInterface window;

        private AbilityController abilityController;

        private IPlayerProvider playerProvider;

        [Inject]
        public void Construct(IPlayerProvider playerProvider)
        {
            this.playerProvider = playerProvider;;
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
            localPlayer.TryGetComponent(out abilityController);

            if (abilityController != null)
            {
                window.LoadData(abilityController.AbilityTypeSlots);
            }

            SubscribeToEvents();
            LoadInterfaceData();
        }

        private void Update()
        {
            if (abilityController != null)
            {
                UpdateSkillsInterface();
            }    
        }

        private void SubscribeToEvents()
        {
            abilityController.OnAbilityAdded += window.AddAbilitySlot;
            abilityController.OnAbilityRemoved += window.RemoveAbilitySlot;

            abilityController.OnAbilityOverriden += OnAbilityOverriden;
        }

        private void UpdateSkillsInterface()
        {
            foreach (AbilityController.AbilityTypeSlot abilityTypeSlot in abilityController.AbilityTypeSlots.Values)
            {
                if (abilityTypeSlot.CurrentAbilitySlot == null) continue;
                window.UpdateAbilitySlotRender(abilityTypeSlot.CurrentAbilitySlot);
            }
        }

        private void LoadInterfaceData()
        {
            window.LoadData(abilityController.AbilityTypeSlots);
        }

        private void OnAbilityOverriden(AbilityController.AbilityOverrideData abilityOverrideData)
        {
            window.RemoveAbilitySlot(abilityOverrideData.overridenAbility);
            window.AddAbilitySlot(abilityOverrideData.overrideAbility);
        }
    }
}