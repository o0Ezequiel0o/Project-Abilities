using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace Zeke.VFX
{
    public abstract class VFXPooledBase : MonoBehaviour
    {
        [SerializeField] protected VisualEffect visualEffect;
        [Tooltip("Time after the VFX returns automatically to the pool if called as oneShot.")]
        [SerializeField] private float oneShotDuration;

        private WaitForSeconds waitForDuration;

        public float OneShotDuration => oneShotDuration;
        protected bool CanPlayOneShot => !waitingCompletition;

        private Coroutine completitionCoroutine;
        private bool waitingCompletition = false;

        protected void StartOneShot()
        {
            if (waitingCompletition) Debug.LogWarning("Cannot play the same VFX OneShot twice.");
            completitionCoroutine = StartCoroutine(WaitForCompletition());
        }

        private void Awake()
        {
            waitForDuration = new WaitForSeconds(oneShotDuration);
        }

        private void OnDisable()
        {
            if (Application.isPlaying && waitingCompletition && completitionCoroutine != null)
            {
                StopCoroutine(completitionCoroutine);
                waitingCompletition = false;
                completitionCoroutine = null;
            }
        }

        private IEnumerator WaitForCompletition()
        {
            waitingCompletition = true;
            yield return waitForDuration;
            EndWaitForCompletition();
        }

        private void EndWaitForCompletition()
        {
            waitingCompletition = false;
            gameObject.SetActive(false);
            completitionCoroutine = null;
        }
    }
}