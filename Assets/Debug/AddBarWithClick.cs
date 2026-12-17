using UnityEngine;
using Zeke.DamageSystem;

public class AddBarWithClick : MonoBehaviour
{
    [SerializeField] private Damageable damageable;
    [SerializeField] private HealthType healthType;

    [Space]

    [SerializeField] private float max = 25f;
    [SerializeField] private float regen = 1f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Health newHealth = damageable.GetOrAddHealth(healthType);
            newHealth.Max.ApplyFlatModifier(max);
            newHealth.Regen.ApplyFlatModifier(regen);
        }
    }
}