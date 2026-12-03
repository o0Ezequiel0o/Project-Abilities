using UnityEngine;
using VContainer;

namespace Zeke.Abilities.UI
{
    public class AbilityScreenLoader : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private AbilityControllerInterface window;

        private AbilityController abilityController;

        private bool playerHasRequiredComponents = false;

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

            playerHasRequiredComponents = newPlayer.TryGetComponent(out abilityController);

            if (!playerHasRequiredComponents) return;

            SubscribeToEvents();
            LoadInterfaceData();
        }

        private void Start()
        {
            if (abilityController != null)
            {
                window.LoadData(abilityController.AbilityTypeSlots);
            }
        }

        private void Update()
        {
            if (playerHasRequiredComponents)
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