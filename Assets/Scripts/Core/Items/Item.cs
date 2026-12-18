using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Zeke.Items
{
    public abstract class Item
    {
        public static bool RollProc(float chance, float coefficient, int luck)
        {
            float effectiveChance = chance * coefficient;

            if (effectiveChance <= 0f) return false;
            if (effectiveChance >= 100f) return true;

            int totalRolls = 1 + Mathf.Abs(luck);
            bool targetOutcome = luck >= 0;

            for (int i = 0; i < totalRolls; i++)
            {
                bool rolled = effectiveChance > Random.Range(0f, 100f);
                if (rolled == targetOutcome)
                {
                    return targetOutcome;
                }
            }

            return !targetOutcome;
        }

        public static bool InProcChain(ItemData data, IReadOnlyList<IProcSource> procChain)
        {
            for (int i = 0; i < procChain.Count; i++)
            {
                if (ReferenceEquals(procChain[i], data))
                {
                    return true;
                }
            }

            return false;
        }

        public abstract ItemData Data { get; }

        public int stacks;

        public virtual void Inject(IObjectResolver resolver)
        {
            resolver.Inject(this);
        }

        public virtual void Initialize() { }

        public virtual void OnRemoved() { }

        public virtual void OnStacksAdded(int amount) { }

        public virtual void OnStacksRemoved(int amount) { }

        public virtual void OnUpdate() { }

        protected bool InProcChain(IReadOnlyList<IProcSource> procChain)
        {
            return InProcChain(Data, procChain);
        }
    }
}