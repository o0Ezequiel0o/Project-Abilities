using UnityEngine;
using Zeke.InteractionSystem;

namespace Zeke.TestingGrounds
{
    public class Button : TargetTrigger, IInteractable, IInteractableTooltipRenderer
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Sprite InteractOverlay { get; private set; }

        public Sprite Icon => null;
        public string Cost => $"On: {active}.";

        private bool active = false;

        public bool CanInteract(GameObject source) => true;

        public bool CanSelect(GameObject source) => true;

        public bool Interact(GameObject source)
        {
            active = !active;

            if (active) InvokeTriggerEnabledEvent(source);
            else InvokeTriggerDisabledEvent(source);

            return true;
        }
    }
}
