using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace Zeke.VFX
{
    public abstract class VFXBase : MonoBehaviour
    {
        [SerializeField] protected VisualEffect visualEffect;

        protected Coroutine completitionCoroutine;
        protected bool waitingCompletition = false;

        protected Transform cachedTransform;

        protected virtual void Reset()
        {
            visualEffect = GetComponentInChildren<VisualEffect>();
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