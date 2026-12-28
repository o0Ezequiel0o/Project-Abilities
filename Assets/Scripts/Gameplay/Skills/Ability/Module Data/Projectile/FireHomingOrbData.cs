using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireHomingOrbData : FireDamageProjectileData<HomingOrbProjectile>
    {
        [SerializeField] private StatConfig pierce;

        [field: Header("Find Target")]
        [field: SerializeField] public float TargetRange;
        [field: SerializeField] public LayerMask TargetLayer;
        [field: SerializeField] public LayerMask BlockLayer;

        public override string Key => "homingOrb";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["pierce"] = pierce;
            tokens["targetRange"] = TargetRange;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireHomingOrb(this, Damage.Create(), pierce.Create());
        }
    }
}