using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Projectiles
{
    public class BoostShieldTest : MonoBehaviour, IProjectileTrigger
    {
        [SerializeField] private float slowSpeedMultiplier = 1f;
        [SerializeField] private float boostSpeedMultiplier = 1f;

        private readonly Dictionary<Projectile, float> projectilesSpeedChangeAmount = new Dictionary<Projectile, float>();

        public void Enter(Projectile projectile)
        {
            float oldSpeed = projectile.Speed;

            if (ProjectileEnteredShield(projectile))
            {
                projectile.Speed *= boostSpeedMultiplier;
            }
            else
            {
                projectile.Speed *= slowSpeedMultiplier;
            }


            projectile.OnDespawn.AddListener(RemoveProjectile);
            projectilesSpeedChangeAmount.Add(projectile, projectile.Speed - oldSpeed);
        }

        public void Exit(Projectile projectile)
        {
            projectile.OnDespawn.RemoveListener(RemoveProjectile);

            projectile.Speed -= projectilesSpeedChangeAmount[projectile];
            projectilesSpeedChangeAmount.Remove(projectile);
        }

        private void RemoveProjectile(Projectile projectile)
        {
            projectilesSpeedChangeAmount.Remove(projectile);
        }

        private bool ProjectileEnteredShield(Projectile projectile)
        {
            float enterDirection = Mathf.Sign((transform.position - projectile.PreviousPosition).normalized.y);
            float shieldDirection = Mathf.Sign(transform.up.y);

            return enterDirection == shieldDirection;
        }
    }
}