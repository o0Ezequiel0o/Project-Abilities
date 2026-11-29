using UnityEngine;

namespace Zeke.DamageSystem.VFX
{
    public class DamageableNumbers : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float displaySize = 1f;

        [Space]

        [SerializeField] private float yStart = 0.5f;
        [SerializeField] private float yLowest = -0.5f;
        [SerializeField] private float yLower = 0.3f;

        [Space]

        [SerializeField] private float xRandom = 0.15f;

        private float currentYoffset = 0f;

        private void Reset()
        {
            displaySize = 1f;
            yStart = 0.5f;
            yLowest = -0.5f;
            yLower = 0.3f;
        }

        private void Awake()
        {
            SubscribeToEvents();
            currentYoffset = yStart;
        }

        private void Update()
        {
            UpdateCurrentOffset(currentYoffset + (DamageNumbersManager.Instance.Config.FloatSpeed * Time.deltaTime));
        }

        private void SubscribeToEvents()
        {
            if (TryGetComponent(out Damageable damageable))
            {
                damageable.onTakenDamage.Subscribe(DisplayDamageNumber);
                damageable.onReceivedHealth.Subscribe(DisplayHealNumber);
            }
        }

        private void DisplayDamageNumber(Damageable.IDealtDamageEvent damageEvent)
        {
            Vector2 spawnOffset = new Vector2(Random.Range(-xRandom, xRandom), currentYoffset);

            DamageNumbersManager.Instance.DisplayDamageNumber(transform.position, gameObject, damageEvent.UncappedDamageDealt, displaySize, spawnOffset);
            UpdateCurrentOffset(currentYoffset - yLower);
        }

        private void DisplayHealNumber(Damageable.IHealedHealthEvent healEvent)
        {
            Vector2 spawnOffset = new Vector2(Random.Range(-xRandom, xRandom), currentYoffset);

            DamageNumbersManager.Instance.DisplayHealNumber(transform.position, gameObject, healEvent.UncappedHealing, displaySize, spawnOffset);
            UpdateCurrentOffset(currentYoffset - yLower);
        }

        private void UpdateCurrentOffset(float newOffsetValue)
        {
            currentYoffset = Mathf.Clamp(newOffsetValue, yLowest, yStart);
        }
    }
}