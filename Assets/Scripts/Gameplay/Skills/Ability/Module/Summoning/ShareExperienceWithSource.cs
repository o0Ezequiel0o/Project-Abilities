using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.UpgradeSystem;

namespace Zeke.Abilities.Modules.Summoning
{
    public class ShareExperienceWithSource : SummonModule
    {
        private readonly ShareExperienceWithSourceData data;
        private readonly Dictionary<GameObject, Action<LevelHandler.ExperienceUpdate>> callbacks = new();

        public ShareExperienceWithSource(ShareExperienceWithSourceData data)
        {
            this.data = data;
        }

        public override void OnSummonSpawn(GameObject summon, GameObject source)
        {
            if (summon.TryGetComponent(out LevelHandler summonLevelHandler) && source.TryGetComponent(out LevelHandler sourceLevelHandler))
            {
                void Callback(LevelHandler.ExperienceUpdate @event)
                {
                    int amountToShare = Mathf.FloorToInt(@event.rawChanged);

                    if (amountToShare > 0)
                    {
                        sourceLevelHandler.GiveExperience(amountToShare);
                    }
                }

                callbacks[summon] = Callback;
                summonLevelHandler.onReceiveExperience.Subscribe(Callback);
            }
        }

        public override void OnDestroy(GameObject summon, GameObject source)
        {
            if (callbacks.TryGetValue(summon, out var callback))
            {
                if (summon != null && summon.TryGetComponent(out LevelHandler summonLevelHandler))
                {
                    summonLevelHandler.onReceiveExperience.Unsubscribe(callback);
                }

                callbacks.Remove(summon);
            }
        }
    }
}