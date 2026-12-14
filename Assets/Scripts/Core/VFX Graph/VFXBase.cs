using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace Zeke.VFX
{
    public abstract class VFXBase : MonoBehaviour
    {
        [SerializeField] protected VisualEffect visualEffect;
        [Tooltip("Time after the VFX returns automatically to the pool if called as oneShot.")]
        [SerializeField] private float oneShotDuration = 0f;
        [SerializeField] private float finishLifetime = 0f;

        private WaitForSeconds waitForOneShot;
        private WaitForSeconds waitForFinishLifetime;

        public float OneShotDuration => oneShotDuration;
        protected bool CanPlayOneShot => !waitingCompletition;

        private Coroutine completitionCoroutine;
        private bool waitingCompletition = false;

        protected void StartOneShot()
        {
            if (waitingCompletition) Debug.LogWarning("VFX cannot start coroutine twice.");
            completitionCoroutine = StartCoroutine(WaitForCompletition(waitForOneShot));
        }

        protected void FinishWithLifetime()
        {
            if (waitingCompletition) Debug.LogWarning("VFX cannot start coroutine twice.");
            completitionCoroutine = StartCoroutine(WaitForCompletition(waitForFinishLifetime));
        }

        protected virtual void Awake()
        {
            waitForOneShot = new WaitForSeconds(oneShotDuration);
            waitForFinishLifetime = new WaitForSeconds(finishLifetime);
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

        private IEnumerator WaitForCompletition(WaitForSeconds wait)
        {
            waitingCompletition = true;
            yield return wait;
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