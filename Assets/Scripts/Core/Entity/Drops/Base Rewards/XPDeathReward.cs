using UnityEngine;
using System;
using Zeke.DamageSystem;
using Zeke.UpgradeSystem;

[Serializable]
public class XPDeathReward : DeathReward
{
    [SerializeField] private int experience;

    public override void DropRewards(GameObject source, Damageable.IKillEvent deathEvent)
    {
        if (deathEvent.SourceUser == null) return;

        if (deathEvent.SourceUser.TryGetComponent(out LevelHandler levelHandler))
        {
            levelHandler.GiveExperience(experience);
        }
    }
}