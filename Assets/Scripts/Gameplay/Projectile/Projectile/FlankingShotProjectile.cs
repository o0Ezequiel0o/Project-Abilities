using UnityEngine;

namespace Zeke.Projectiles
{
    public class FlankingShotProjectile : BasicProjectile
    {
        [Header("Flanking Shot")]
        [SerializeField] private float pierceDamageMultiplier;

        protected override void OnHit(GameObject receiver)
        {
            Damage *= pierceDamageMultiplier;
        }
    }
}