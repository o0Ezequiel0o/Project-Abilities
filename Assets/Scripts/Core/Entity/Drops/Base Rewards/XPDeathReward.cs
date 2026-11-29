using UnityEngine;
using System;
using Zeke.Core.Damage;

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