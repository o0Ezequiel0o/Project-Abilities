using System.Collections.Generic;
using UnityEngine;
using Zeke.Entities;
using System;

namespace Zeke.Abilities.Modules.Summoning
{
    public class ShareMoneyWithSource : SummonModule
    {
        private readonly ShareMoneyWithSourceData data;
        private readonly Dictionary<GameObject, Action<MoneyHandler.MoneyUpdateEvent>> callbacks = new();

        public ShareMoneyWithSource(ShareMoneyWithSourceData data)
        {
            this.data = data;
        }

        public override void OnSummonSpawn(GameObject summon, GameObject source)
        {
            if (summon.TryGetComponent(out MoneyHandler summonMoneyHandler) && source.TryGetComponent(out MoneyHandler sourceMoneyHandler))
            {
                void Callback(MoneyHandler.MoneyUpdateEvent @event)
                {
                    int amountToShare = Mathf.FloorToInt(@event.rawChanged);

                    if (amountToShare > 0)
                    {
                        sourceMoneyHandler.GiveMoney(amountToShare);
                    }
                }

                callbacks[summon] = Callback;
                summonMoneyHandler.onReceiveMoney.Subscribe(Callback);
            }
        }

        public override void OnDestroy(GameObject summon, GameObject source)
        {
            if (callbacks.TryGetValue(summon, out var callback))
            {
                if (summon != null && summon.TryGetComponent(out MoneyHandler summonMoneyHandler))
                {
                    summonMoneyHandler.onReceiveMoney.Unsubscribe(callback);
                }

                callbacks.Remove(summon);
            }
        }
    }
}