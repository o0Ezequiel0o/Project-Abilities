using UnityEngine;

namespace Zeke.Items
{
    internal sealed class __RUNTIME_CLASS__ : Item
    {
        public override ItemData Data => data;

        private readonly __DATA_CLASS__ data;
        private readonly GameObject source;

        public __RUNTIME_CLASS__(__DATA_CLASS__ data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }
        
        public override void Initialize() { }
        public override void OnRemoved() { }
    }
}