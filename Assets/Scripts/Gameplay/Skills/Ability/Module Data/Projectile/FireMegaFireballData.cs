using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireMegaFireballData : FireDamageProjectileData<MegaFireballProjectile>
    {
        [SerializeField] private Stat fireballsAmount;
        [field: SerializeField] public float ExplosionRadius { get; private set; }

        public override string Key => "megaFireball";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["fireballsAmount"] = fireballsAmount;
            tokens["explosionRadius"] = ExplosionRadius;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireMegaFireball(this, Damage.DeepCopy(), Pierce.DeepCopy(), fireballsAmount.DeepCopy());
        }
    }
}