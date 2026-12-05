using UnityEngine;
using Zeke.EventSystem;

namespace Zeke.InteractionSystem
{
    public readonly struct InteractionEvent : IEvent
    {
        public readonly GameObject source;

        public readonly GameObject gameObject;
        public readonly bool success;

        public InteractionEvent(GameObject source, GameObject gameObject, bool success)
        {
            this.source = source;

            this.gameObject = gameObject;
            this.success = success;
        }
    }
}