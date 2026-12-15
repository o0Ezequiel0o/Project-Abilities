using UnityEngine;
using VContainer;
using Zeke.Projectiles;

namespace Zeke.VFX.Projectiles
{
    [RequireComponent(typeof(Projectile))]
    public abstract class ProjectileEventVFX : MonoBehaviour
    {
        [SerializeField] protected Projectile projectile;
        [SerializeField] protected OneShotVFX vfx;

        private VFXGraphPool pool;

        [Inject]
        public void Construct(VFXGraphPool pool)
        {
            this.pool = pool;
        }

        protected virtual void Reset()
        {
            projectile = GetComponent<Projectile>();
        }

        protected void PlayVFX(Vector3 position)
        {
            if (pool != null)
            {
                OneShotVFX instance = pool.Get(vfx);
                instance.transform.position = position;
                instance.gameObject.SetActive(true);
                instance.PlayOneShot();
            }    
        }
    }
}