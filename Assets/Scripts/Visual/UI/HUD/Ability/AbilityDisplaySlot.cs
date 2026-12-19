using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Zeke.Abilities.UI
{
    public class AbilityDisplaySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Dependency")]
        [SerializeField] private Image background;
        [SerializeField] private TextMeshProUGUI chargesText;

        [Header("Overlays")]
        [SerializeField] private Image cooldownOverlay;
        [SerializeField] private Image durationOverlay;
        [SerializeField] private Image usableOverlay;

        [Space]
        [SerializeField] private StatusBar cooldownBar;
        [SerializeField] private StatusBar durationBar;

        private int lastDisplayedCharges = int.MinValue;

        public event Action<AbilityDisplaySlot> OnPointerEntered;
        public event Action<AbilityDisplaySlot> OnPointerExited;

        public Sprite Background
        {
            get => background.sprite;
            set => background.sprite = value;
        }

        public Sprite CooldownSprite
        {
            get => cooldownOverlay.sprite;
            set => cooldownOverlay.sprite = value;
        }

        public Sprite DurationSprite
        {
            get => durationOverlay.sprite;
            set => durationOverlay.sprite = value;
        }

        public Sprite UsableSprite
        {
            get => usableOverlay.sprite;
            set => usableOverlay.sprite = value;
        }

        public void OnPointerEnter(PointerEventData eventData) => OnPointerEntered?.Invoke(this);
        public void OnPointerExit(PointerEventData eventData) => OnPointerExited?.Invoke(this);

        public void UpdateCooldownBar(float fillAmount) => cooldownBar.UpdateBar(fillAmount);
        public void UpdateDurationBar(float fillAmount) => durationBar.UpdateBar(fillAmount);

        public void UpdateUseState(int charges, bool durationActive)
        {
            bool activeWithNoCharges = charges <= 0 && durationActive;
            if (usableOverlay.gameObject.activeSelf != activeWithNoCharges)
                usableOverlay.gameObject.SetActive(activeWithNoCharges);
        }

        public void UpdateChargesText(int amount)
        {
            if (lastDisplayedCharges != amount)
            {
                lastDisplayedCharges = amount;
                chargesText.SetText("{0}", amount);
            }
        }

        public void ClearChargesText()
        {
            if (lastDisplayedCharges != -1)
            {
                lastDisplayedCharges = -1;
                chargesText.text = string.Empty;
            }
        }
    }
}