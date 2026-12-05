using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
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
            throw new System.NotImplementedException();
        }
    }
}