using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Entities;
using Zeke.UpgradeSystem;
using VContainer;
using VContainer.Unity;

namespace Zeke.Items
{
    public class CursedSkullItem : Item
    {
        public override ItemData Data => data;
        private readonly CursedSkullItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private IObjectResolver resolver;
        private TeamManager teamManager;

        public CursedSkullItem(CursedSkullItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        [Inject]
        public void Construct(IObjectResolver resolver, TeamManager teamManager)
        {
            this.resolver = resolver;
            this.teamManager = teamManager;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnKill.Subscribe(OnKill, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnKill.Unsubscribe(OnKill);
            }
        }

        private void OnKill(Damageable.IKillEvent damageEvent)
        {
            if (!RollProc(data.Chance, 1f, itemHandler.Luck.ValueInt)) return;
            if (damageEvent.Receiver != null && damageEvent.Receiver.gameObject == source) return;

            GameObject summon = resolver.Instantiate(data.Prefab, damageEvent.Receiver.transform.position, Quaternion.identity);

            if (summon.TryGetComponent(out TeamIdentifier teamIdentifier))
            {
                teamIdentifier.ChangeTeam(teamManager.GetTeam(source));
            }

            int extraLevels = Mathf.FloorToInt(data.ExtraLevels.GetValue(stacks));

            if (summon.TryGetComponent(out LevelHandler levelHandler))
            {
                levelHandler.IncreaseLevel(extraLevels);

                if (source.TryGetComponent(out LevelHandler sourceLevelHandler))
                {
                    //levelHandler.onReceiveExperience.Subscribe(sourceLevelHandler.GiveExperience);
                }
            }

            if (summon.TryGetComponent(out MoneyHandler wallet) && source.TryGetComponent(out MoneyHandler sourceWallet))
            {
                //wallet.onReceiveMoney.Subscribe(sourceWallet.GiveMoney);
            }
        }
    }
}