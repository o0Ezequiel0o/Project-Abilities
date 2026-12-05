using System;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

namespace Zeke.Tooltips
{
    public class UITooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Func<string> description;

        private bool inside = false;

        private Tooltip tooltip;

        [Inject]
        public void Construct(Tooltip tooltip)
        {
            this.tooltip = tooltip;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!inside)
            {
                tooltip.Show(description?.Invoke());
                inside = true;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (inside)
            {
                tooltip.Hide();
                inside = false;
            }
        }

        private void OnDisable()
        {
            if (inside) tooltip.Hide();
        }
    }
}