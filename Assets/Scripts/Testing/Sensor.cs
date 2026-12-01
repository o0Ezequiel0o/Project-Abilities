using UnityEngine;

namespace Zeke.TestingGrounds
{
    public class Sensor : TargetTrigger
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            InvokeTriggerEnabledEvent(collision.gameObject);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            InvokeTriggerDisabledEvent(collision.gameObject);
        }
    }
}