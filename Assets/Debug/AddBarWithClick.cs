using UnityEngine;
using Zeke.DamageSystem;

public class AddBarWithClick : MonoBehaviour
{
    [SerializeField] private Damageable damageable;
    [SerializeField] private HealthType healthType;

    [Space]

    [SerializeField] private HealthLayer template;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            damageable.GetOrAddHealthLayerWithValues(healthType, template);
        }
    }
}