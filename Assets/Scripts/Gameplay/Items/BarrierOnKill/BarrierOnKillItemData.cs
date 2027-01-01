using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Blood Debt", menuName = "Item/Items/BloodDebt", order = 1)]
    public class BarrierOnKillItemData : ItemData
    {
        public override string Description => throw new NotImplementedException();

        public override Item CreateItem(GameObject source)
        {
            throw new NotImplementedException();
        }
    }
}
