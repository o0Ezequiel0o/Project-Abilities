using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace Zeke.VFX
{
    public abstract class VFXBase : MonoBehaviour
    {
        [SerializeField] protected VisualEffect visualEffect;
        [Tooltip("Time after the VFX returns automatically to the pool if called as oneShot.")]
        [SerializeField] private float finishLifetime = 0f;

        protected Coroutine completitionCoroutine;
        protected bool waitingCompletition = false;

        protected Transform cachedTransform;

        private WaitForSeconds waitForFinishLifetime;

        protected void FinishWithLifetime()
        {
            if (waitingCompletition) Debug.LogWarning("VFX cannot start coroutine twice.");
            completitionCoroutine = StartCoroutine(WaitForCompletition(waitForFinishLifetime));
        }

        protected IEnumerator WaitForCompletition(WaitForSeconds wait)
        {
            waitingCompletition = true;
            yield return wait;
            EndWaitForCompletition();
        }

        protected virtual void Awake()
        {
            cachedTransform = transform;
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

        private void EndWaitForCompletition()
        {
            waitingCompletition = false;
            gameObject.SetActive(false);
            completitionCoroutine = null;
        }
    }
}