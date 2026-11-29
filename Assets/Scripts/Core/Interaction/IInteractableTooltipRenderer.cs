using UnityEngine;

namespace Zeke.InteractionSystem
{
    public interface IInteractableTooltipRenderer
    {
        public Sprite Icon { get; }
        public string Name { get; }
        public string Cost { get; }
    }
}