using System;

namespace Zeke.Tooltips
{
	public interface ILinkHoverHandler
    {
        public event Action<LinkHoverEventInfo> OnHoverEnterLink;
        public event Action<LinkHoverEventInfo> OnHoverStayLink;
        public event Action<LinkHoverEventInfo> OnHoverExitLink;
    }
}