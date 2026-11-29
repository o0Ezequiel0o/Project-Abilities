using UnityEngine;
using System;
using Zeke.Damage;

[Serializable]
public abstract class DeathReward
{
    public abstract void DropRewards(GameObject source, Damageable.IKillEvent deathEvent);
}