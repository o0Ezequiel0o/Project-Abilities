using UnityEngine;

namespace Zeke.Projectiles
{
    public class FlankingShotProjectile : BasicProjectileBase
    {
        [Header("Flanking Shot")]
        [SerializeField] private float pierceDamageMultiplier;

        protected override void OnHit(GameObject receiver)
        {
            Damage *= pierceDamageMultiplier;
        }
    }
}