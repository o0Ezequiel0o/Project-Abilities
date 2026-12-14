using UnityEngine;

namespace Zeke.VFX
{
    public class ContinuousVFX : VFXBase
    {
        [Header("Loop-End / Lifetime")]
        [Tooltip("How long should the vfx live before returning after looping stops?")]
        [SerializeField] private float finishLifetime = 0f;

        private WaitForSeconds waitForFinishLifetime;

        public void Play() => visualEffect.Play();

        public void Play(Vector3 position)
        {
            cachedTransform.position = position;
            Play();
        }

        public void Stop()
        {
            visualEffect.Stop();
            FinishWithLifetime();
        }

        protected override void Awake()
        {
            base.Awake();
            waitForFinishLifetime = new WaitForSeconds(finishLifetime);
        }

        protected void FinishWithLifetime()
        {
            if (waitingCompletition) Debug.LogWarning("VFX cannot start coroutine twice.");
            else if (finishLifetime == 0f) gameObject.SetActive(false);
            else completitionCoroutine = StartCoroutine(WaitForCompletition(waitForFinishLifetime));
        }
    }
}
