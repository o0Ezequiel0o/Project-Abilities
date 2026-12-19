using UnityEngine;
using VContainer; 
using Zeke.Projectiles;

namespace Zeke.SoundSystem.Projectiles
{
    [RequireComponent(typeof(Projectile))]
    public class ProjectileEventCue : MonoBehaviour
    {
        [SerializeField] protected Projectile projectile;
        [SerializeField] private AudioCue cue;

        private ICuePlayer cuePlayer;

        [Inject]
        public void Construct(ICuePlayer cuePlayer)
        {
            this.cuePlayer = cuePlayer;
        }

        protected virtual void Reset()
        {
            projectile = GetComponent<Projectile>();
        }

        protected void PlayCue(Vector3 position)
        {
            cuePlayer.PlayOneShot(new CueTriggerEvent(cue, position));
        }
    }
}