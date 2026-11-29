using UnityEngine;
using System;
using Zeke.DamageSystem;
using Zeke.Entities;

[Serializable]
public class GoldDeathReward : DeathReward
{
    [SerializeField] private int gold;

    public override void DropRewards(GameObject source, Damageable.IKillEvent deathEvent)
    {
        if (deathEvent.SourceUser == null) return;

        if (deathEvent.SourceUser.TryGetComponent(out MoneyHandler wallet))
        {
            wallet.GiveMoney(Mathf.FloorToInt(gold));
        }
    }
}