using UnityEngine;
using Zeke.StatusEffects;

public class GiveStatusEffect : MonoBehaviour
{
    [SerializeField] private GameObject source;
    [SerializeField] private StatusEffectData effect;
    [SerializeField] private int stacks;

    private void Start()
    {
        if (gameObject.TryGetComponent(out StatusEffectHandler handler))
        {
            handler.ApplyEffect(effect, source, stacks);
        }
    }
}