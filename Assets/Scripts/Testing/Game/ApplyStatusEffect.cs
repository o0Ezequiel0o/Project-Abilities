using UnityEngine;
using Zeke.StatusEffects;

public class ApplyStatusEffect : MonoBehaviour
{
    [SerializeField] private GameObject source;
    [SerializeField] private StatusEffectData statusEffect;
    [SerializeField] private int stacks = 1;

    private void Start()
    {
        if (gameObject.TryGetComponent(out StatusEffectHandler handler))
        {
            handler.ApplyEffect(statusEffect, source, stacks);
        }
    }
}