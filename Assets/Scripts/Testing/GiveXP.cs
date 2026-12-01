using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zeke.UpgradeSystem;

namespace Zeke.TestingGrounds
{
    public class GiveXP : MonoBehaviour
    {
        [SerializeField] private TargetTrigger trigger;

        [Space]

        [SerializeField] private TMP_Text displayText;

        [Space]

        [SerializeField] private int experience = 15;

        private void Awake()
        {
            trigger.OnTriggerEnabled += ApplyEffect;
        }

        private void Start()
        {
            displayText.SetText($"Receive {experience} experience.");
        }

        private void ApplyEffect(GameObject source)
        {
            if (source.TryGetComponent(out LevelHandler levelHandler))
            {
                levelHandler.GiveExperience(experience);
            }
        }

        private void OnDrawGizmos()
        {
            if (trigger == null) return;

            Debug.DrawLine(transform.position, trigger.transform.position, Color.white);
        }
    }
}