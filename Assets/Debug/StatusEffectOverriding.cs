using UnityEngine;
using Zeke.StatusEffects;

public class StatusEffectOverriding : MonoBehaviour
{
    [SerializeField] private StatusEffectData effect1;
    [SerializeField] private StatusEffectData effect2;

    [Space]

    [SerializeField] private StatusEffectHandler target;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            target.ApplyEffect(effect1, target.gameObject, 1);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            target.ApplyEffect(effect2, target.gameObject, 1);
        }
    }
}