using TMPro;
using UnityEngine;
using Zeke.StatusEffects;

namespace Zeke.TestingGrounds
{
    public class GiveStatusEffect : MonoBehaviour
    {
        [SerializeField] private TargetTrigger trigger;

        [Space]

        [SerializeField] private TMP_Text displayText;

        [Space]

        [SerializeField] private StatusEffectData effect;
        [SerializeField] private int stacks = 1;

        private void Awake()
        {
            trigger.OnTriggerEnabled += ApplyEffect;
        }

        private void Start()
        {
            displayText.SetText($"Apply {stacks} stacks of {effect.name}.");
        }

        private void ApplyEffect(GameObject source)
        {
            if (source.TryGetComponent(out StatusEffectHandler handler))
            {
                handler.ApplyEffect(effect, gameObject, stacks);
            }
        }

        private void OnDrawGizmos()
        {
            if (trigger == null) return;

            Debug.DrawLine(transform.position, trigger.transform.position, Color.white);
        }
    }
}