using UnityEngine;

namespace Zeke.VFX
{
    public class LightingSparkVFX : VFXBase
    {
        private Transform cachedTransform;

        public void PlayOneShot(Vector3 position)
        {
            cachedTransform.position = position;
            PlayOneShot();
        }

        public void PlayOneShot()
        {
            visualEffect.Play();
            StartOneShot();
        }

        protected override void Awake()
        {
            base.Awake();
            cachedTransform = transform;
        }
    }
}