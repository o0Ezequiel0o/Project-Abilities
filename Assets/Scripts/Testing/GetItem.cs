using TMPro;
using UnityEngine;
using Zeke.Items;

namespace Zeke.TestingGrounds
{
    public class GetItem : MonoBehaviour
    {
        [SerializeField] private TargetTrigger trigger;

        [Space]

        [SerializeField] private TMP_Text displayText;

        [Space]

        [SerializeField] private ItemData item;
        [SerializeField] private int stacks = 1;

        private void Awake()
        {
            trigger.OnTriggerEnabled += ApplyEffect;
        }

        private void Start()
        {
            displayText.SetText($"Receive {stacks} stacks of {item.Name}.");
        }

        private void ApplyEffect(GameObject source)
        {
            if (source.TryGetComponent(out ItemHandler handler))
            {
                handler.AddItem(item);
            }
        }

        private void OnDrawGizmos()
        {
            if (trigger == null) return;

            Debug.DrawLine(transform.position, trigger.transform.position, Color.white);
        }
    }
}
