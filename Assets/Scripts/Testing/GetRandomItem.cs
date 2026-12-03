using TMPro;
using UnityEngine;
using Zeke.Items;

namespace Zeke.TestingGrounds
{
    public class GetRandomItem : MonoBehaviour
    {
        [SerializeField] private TargetTrigger trigger;

        [Space]

        [SerializeField] private TMP_Text displayText;

        [Space]

        [SerializeField] private int stacks = 1;
        [SerializeField] private ItemRarity rarity;

        private void Awake()
        {
            trigger.OnTriggerEnabled += ApplyEffect;
        }

        private void Start()
        {
            displayText.SetText($"Receive {stacks} random items.");
        }

        private void ApplyEffect(GameObject source)
        {
            if (source.TryGetComponent(out ItemHandler handler))
            {
                for (int i = 0; i < stacks; i++)
                {
                    //handler.AddItem(ItemRegistry.Instance.GetRandomItem(rarity));
                }
            }
        }

        private void OnDrawGizmos()
        {
            if (trigger == null) return;

            Debug.DrawLine(transform.position, trigger.transform.position, Color.white);
        }
    }
}