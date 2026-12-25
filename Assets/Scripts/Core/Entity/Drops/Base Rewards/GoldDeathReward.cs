using UnityEngine;
using System;
using Zeke.DamageSystem;
using Zeke.Entities;

[Serializable]
public class GoldDeathReward : DeathReward
{
    [SerializeField] private int gold;

    public override void DropRewards(GameObject source, IKillEvent deathEvent)
    {
        if (deathEvent.Source.dealer == null) return;

        if (deathEvent.Source.dealer.TryGetComponent(out MoneyHandler wallet))
        {
            wallet.GiveMoney(Mathf.FloorToInt(gold));
        }
    }
}