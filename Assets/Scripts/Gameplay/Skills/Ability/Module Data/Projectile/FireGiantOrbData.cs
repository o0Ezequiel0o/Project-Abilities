using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireGiantOrbData : FireDamageProjectileData<GiantOrbProjectile>
    {
        [SerializeField] private Stat smallOrbDamage;
        [SerializeField] private Stat smallOrbSpeed;
        [SerializeField] private Stat smallOrbRange;
        [SerializeField] private Stat smallOrbPierce;

        public override string Key => "giantOrb";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["smallOrbDamage"] = smallOrbDamage;
            tokens["smallOrbSpeed"] = smallOrbSpeed;
            tokens["smallOrbRange"] = smallOrbRange;
            tokens["smallOrbPierce"] = smallOrbPierce;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireGiantOrb(this, Damage.DeepCopy(), Pierce.DeepCopy(), smallOrbDamage.DeepCopy(), smallOrbSpeed.DeepCopy(), smallOrbRange.DeepCopy(), smallOrbPierce.DeepCopy());
        }
    }
}