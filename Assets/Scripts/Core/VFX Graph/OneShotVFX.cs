using UnityEngine;

namespace Zeke.VFX
{
    public class OneShotVFX : VFXBase
    {
        [Header("One-Shot Play")]
        [SerializeField] private float oneShotDuration = 0f;

        private WaitForSeconds waitForOneShot;

        public void Play()
        {
            visualEffect.Play();
        }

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
            waitForOneShot = new WaitForSeconds(oneShotDuration);
        }

        private void StartOneShot()
        {
            if (waitingCompletition) Debug.LogWarning("VFX cannot start coroutine twice.");
            completitionCoroutine = StartCoroutine(WaitForCompletition(waitForOneShot));
        }
    }
}