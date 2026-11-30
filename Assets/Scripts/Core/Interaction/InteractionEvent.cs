using UnityEngine;
using Zeke.EventSystem;

namespace Zeke.InteractionSystem
{
    public readonly struct InteractionEvent : IGlobalEvent
    {
        public readonly GameObject gameObject;
        public readonly bool success;

        public InteractionEvent(GameObject gameObject, bool success)
        {
            this.gameObject = gameObject;
            this.success = success;
        }
    }
}