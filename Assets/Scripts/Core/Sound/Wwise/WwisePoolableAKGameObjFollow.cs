using UnityEngine;

namespace Zeke.SoundSystem
{
    public class WwisePoolableAKGameObjFollow : WwisePoolableAKGameObjBase
    {
        public GameObject Source { get; set; }

        public override void OnReleasedFromPool()
        {
            base.OnReleasedFromPool();
        }

        public override void OnRetrievedFromPool()
        {
            base.OnRetrievedFromPool();
            Source = null;
        }

        private void LateUpdate()
        {
            if (Source != null && Source.activeInHierarchy)
            {
                FollowTarget();
            }
        }

        private void FollowTarget()
        {
            transform.position = Source.transform.position;
        }
    }
}