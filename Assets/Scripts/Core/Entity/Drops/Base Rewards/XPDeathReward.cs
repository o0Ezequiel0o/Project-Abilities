using UnityEngine;
using System;
using Zeke.DamageSystem;
using Zeke.UpgradeSystem;

[Serializable]
public class XPDeathReward : DeathReward
{
    [SerializeField] private int experience;

    public override void DropRewards(GameObject source, IKillEvent deathEvent)
    {
        if (deathEvent.Source.dealer == null) return;

        if (deathEvent.Source.dealer.TryGetComponent(out LevelHandler levelHandler))
        {
            levelHandler.GiveExperience(experience);
        }
    }
}