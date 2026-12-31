using System.Collections.Generic;
using UnityEngine;

namespace Zeke.DamageSystem
{
    public class DamageableEventPool : MonoBehaviour
    {
        private struct PendingReturn<T>
        {
            public T item;
            public int returnFrame;
        }

        private readonly Stack<DamageEvent> damageEvents = new Stack<DamageEvent>();
        private readonly Stack<HealEvent> healEvents = new Stack<HealEvent>();

        private readonly List<PendingReturn<DamageEvent>> pendingDamageReturns = new List<PendingReturn<DamageEvent>>();
        private readonly List<PendingReturn<HealEvent>> pendingHealReturns = new List<PendingReturn<HealEvent>>();

        public DamageEvent GetDamage(DamageInfo damageInfo, Damageable receiver, DamageableEventSource source, IReadOnlyList<IProcSource> procChain)
        {
            if (damageEvents.Count == 0)
            {
                return new DamageEvent(this).Initialize(damageInfo, receiver, source, procChain);
            }

            return damageEvents.Pop().Initialize(damageInfo, receiver, source, procChain);
        }

        public void ReturnDamageNextFrame(DamageEvent damageEvent)
        {
            QueueReturn(damageEvent, pendingDamageReturns);
        }

        public HealEvent GetHeal(HealInfo healInfo, Damageable receiver, DamageableEventSource source, List<IProcSource> procChain)
        {
            if (healEvents.Count == 0)
            {
                return new HealEvent(this).Initialize(healInfo, receiver, source, procChain);
            }

            return healEvents.Pop().Initialize(healInfo, receiver, source, procChain);
        }

        public void ReturnHealNextFrame(HealEvent healEvent)
        {
            QueueReturn(healEvent, pendingHealReturns);
        }

        private static void QueueReturn<T>(T item, List<PendingReturn<T>> pendingList)
        {
            PendingReturn<T> entry;
            entry.item = item;
            entry.returnFrame = Time.frameCount;
            pendingList.Add(entry);
        }

        private static void FlushPending<T>(List<PendingReturn<T>> pendingList, Stack<T> targetPool, int currentFrame)
        {
            for (int i = pendingList.Count - 1; i >= 0; i--)
            {
                PendingReturn<T> entry = pendingList[i];
                if (currentFrame <= entry.returnFrame)
                {
                    continue;
                }

                int lastIndex = pendingList.Count - 1;
                pendingList[i] = pendingList[lastIndex];
                pendingList.RemoveAt(lastIndex);

                targetPool.Push(entry.item);
            }
        }

        private void LateUpdate()
        {
            int currentFrame = Time.frameCount;
            FlushPending(pendingDamageReturns, damageEvents, currentFrame);
            FlushPending(pendingHealReturns, healEvents, currentFrame);
        }
    }
}