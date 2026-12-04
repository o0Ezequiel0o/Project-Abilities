using UnityEngine;
using Zeke.Collections;
using Zeke.Stats;

namespace Zeke.Entities
{
    public class MoneyHandler : MonoBehaviour
    {
        [field: SerializeField] public Stat GoldMultiplier { get; private set; }

        public int Money { get; private set; }

        public readonly OrderedAction<MoneyUpdateEvent> onReceiveMoney = new OrderedAction<MoneyUpdateEvent>();
        public readonly OrderedAction<MoneyUpdateEvent> onReceivedMoney = new OrderedAction<MoneyUpdateEvent>();

        public readonly OrderedAction<MoneyUpdateEvent> onUsedMoney = new OrderedAction<MoneyUpdateEvent>();

        public void GiveMoney(int change)
        {
            int rawChange = Mathf.Max(0, change);

            change = Mathf.FloorToInt(rawChange * GoldMultiplier.Value);

            if (rawChange > 0 && change <= 0 && GoldMultiplier.Value > 0f)
            {
                change = 1;
            }

            onReceiveMoney?.Invoke(new MoneyUpdateEvent(Money, change, rawChange));

            Money += change;

            onReceivedMoney?.Invoke(new MoneyUpdateEvent(Money, change, rawChange));
        }

        public void UseMoney(int change)
        {
            int previousMoney = Money;
            Money = Mathf.Max(Money - change, 0);

            int changed = Money - previousMoney;

            onUsedMoney?.Invoke(new MoneyUpdateEvent(Money, changed, changed));
        }

        public readonly struct MoneyUpdateEvent
        {
            public readonly int money;
            public readonly int changed;
            public readonly int rawChanged;

            public MoneyUpdateEvent(int money, int changed, int rawChanged)
            {
                this.money = money;
                this.changed = changed;
                this.rawChanged = rawChanged;
            }
        }
    }
}