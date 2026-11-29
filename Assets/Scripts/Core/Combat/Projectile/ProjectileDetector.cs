using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.Projectiles
{
    public class ProjectileDetector : MonoBehaviour, IProjectileTrigger
    {
        public event Action<Projectile> OnProjectileEnter;
        public event Action<Projectile> OnProjectileExit;

        public List<Projectile> Projectiles { get; private set; } = new List<Projectile>();

        public void Enter(Projectile projectile)
        {
            OnProjectileEnter?.Invoke(projectile);
            Projectiles.Add(projectile);
        }

        public void Exit(Projectile projectile)
        {
            OnProjectileExit?.Invoke(projectile);
            Projectiles.Remove(projectile);
        }
    }
}