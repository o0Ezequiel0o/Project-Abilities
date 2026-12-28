using System.Collections.Generic;
using UnityEngine;
using VContainer;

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

        private DamageableNumbersPool numbersPool;

        [Inject]
        public void Construct(DamageableNumbersPool numbersPool)
        {
            this.numbersPool = numbersPool;
        }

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
            enabled = false;
        }

        private void Update()
        {
            UpdateCurrentOffset(currentYoffset + (numbersPool.Config.FloatSpeed * Time.deltaTime));
        }

        private void SubscribeToEvents()
        {
            if (TryGetComponent(out Damageable damageable))
            {
                damageable.onPostTakeDamage.Subscribe(DisplayDamageNumber);
                damageable.onPostReceiveHealth.Subscribe(DisplayHealNumber);
            }
        }

        private void DisplayDamageNumber(IPostDealDamageEvent damageEvent)
        {
            Vector2 spawnOffset = new Vector2(Random.Range(-xRandom, xRandom), currentYoffset);

            numbersPool.DisplayDamageNumber(transform.position, gameObject, damageEvent.UncappedDamageDealt, displaySize, spawnOffset);
            UpdateCurrentOffset(currentYoffset - yLower);
            enabled = true;
        }

        private void DisplayHealNumber(IPostHealHealthEvent healEvent)
        {
            IReadOnlyList<HealthHealedInfo> healedInfo = healEvent.GetHealthHealed();

            if (healedInfo.Count == 0) return;

            Vector2 spawnOffset = new Vector2(Random.Range(-xRandom, xRandom), currentYoffset);

            numbersPool.DisplayHealNumber(transform.position, gameObject, healEvent.UncappedHealing, displaySize, spawnOffset, healedInfo[0].layer);
            UpdateCurrentOffset(currentYoffset - yLower);
            enabled = true;
        }

        private void UpdateCurrentOffset(float newOffsetValue)
        {
            currentYoffset = Mathf.Clamp(newOffsetValue, yLowest, yStart);
            if (currentYoffset == yStart) enabled = false;
        }
    }
}