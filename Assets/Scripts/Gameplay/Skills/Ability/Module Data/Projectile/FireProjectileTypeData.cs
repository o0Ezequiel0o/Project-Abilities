using System;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public abstract class FireProjectileTypeData
    {
        public abstract string Key { get; }

        public abstract void PopulateTokens(Dictionary<string, object> tokens);

        public abstract FireProjectileType CreateProjectileTypeModule();
    }
}