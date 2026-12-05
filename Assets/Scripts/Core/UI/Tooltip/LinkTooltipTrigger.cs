using UnityEngine;
using VContainer;

namespace Zeke.Tooltips
{
    [RequireComponent(typeof(ILinkHoverHandler))]
    public class LinkTooltipTrigger : MonoBehaviour
    {
        [SerializeField] private TooltipLinksDB tooltipLinksDB;

        private ILinkHoverHandler linkHoverEvents;

        private bool inside = false;

        private Tooltip tooltip;

        [Inject]
        public void Construct(Tooltip tooltip)
        {
            this.tooltip = tooltip;
        }

        private void Awake()
        {
            linkHoverEvents = GetComponent<ILinkHoverHandler>();
        }

        private void OnEnable()
        {
            linkHoverEvents.OnHoverEnterLink += OnHoverEnterLink;
            linkHoverEvents.OnHoverExitLink += OnHoverExitLink;
        }

        private void OnDisable()
        {
            linkHoverEvents.OnHoverEnterLink -= OnHoverEnterLink;
            linkHoverEvents.OnHoverExitLink -= OnHoverExitLink;

            if (inside)
            {
                tooltip.Hide();
            }
        }

        private void OnHoverEnterLink(LinkHoverEventInfo linkHoverEventInfo)
        {
            if (inside) return;

            if (tooltipLinksDB.TryGetValue(linkHoverEventInfo.id, out TooltipLinksDB.TooltipInfo toolTipInfo))
            {
                tooltip.Show(toolTipInfo.description);
            }

            inside = true;
        }

        private void OnHoverExitLink(LinkHoverEventInfo linkHoverEventInfo)
        {
            if (!inside) return;

            tooltip.Hide();
            inside = false;
        }
    }
}