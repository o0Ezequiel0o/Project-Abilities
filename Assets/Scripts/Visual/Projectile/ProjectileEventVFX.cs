using System;
using UnityEngine;
using VContainer;
using Zeke.Projectiles;

namespace Zeke.VFX.Projectiles
{
    [RequireComponent(typeof(Projectile))]
    public abstract class ProjectileEventVFX : MonoBehaviour
    {
        [SerializeField] protected Projectile projectile;
        [SerializeReference, SerializeReferenceDropdown] IPlayEvent @event;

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
            @event?.PlayVFX(pool, position);
        }
    }

    public interface IPlayEvent
    {
        public void PlayVFX(VFXGraphPool pool, Vector3 position);
    }

    [Serializable]
    public struct OneShot : IPlayEvent
    {
        [SerializeField] private OneShotVFX vfx;

        public readonly void PlayVFX(VFXGraphPool pool, Vector3 position)
        {
            OneShotVFX instance = pool.Get(vfx);
            instance.transform.position = position;
            instance.gameObject.SetActive(true);
            instance.PlayOneShot();
        }
    }

    [Serializable]
    public struct GlobalBurst : IPlayEvent
    {
        [SerializeField] private GlobalPositionBurstVFX vfx;

        public readonly void PlayVFX(VFXGraphPool pool, Vector3 position)
        {
            pool.GetGlobal(vfx).PlayAt(position);
        }
    }
}