using System;
using UnityEngine;

namespace Zeke.TestingGrounds
{
    public abstract class TargetTrigger : MonoBehaviour
    {
        public event Action<GameObject> OnTriggerEnabled;
        public event Action<GameObject> OnTriggerDisabled;

        protected void InvokeTriggerEnabledEvent(GameObject target) => OnTriggerEnabled?.Invoke(target);
        protected void InvokeTriggerDisabledEvent(GameObject target) => OnTriggerDisabled?.Invoke(target);
    }
}