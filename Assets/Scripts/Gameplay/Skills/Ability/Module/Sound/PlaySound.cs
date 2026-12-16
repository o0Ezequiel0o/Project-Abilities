using UnityEngine;
using VContainer;
using Zeke.SoundSystem;

namespace Zeke.Abilities.Modules
{
    public class PlaySound : AbilityModule
    {
        private readonly PlaySoundData data;

        private GameObject source;
        private ICuePlayer cuePlayer;

        public PlaySound(PlaySoundData data)
        {
            this.data = data;
        }

        [Inject]
        public void Construct(ICuePlayer cuePlayer)
        {
            this.cuePlayer = cuePlayer;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.source = source;
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            if (data.OneShot)
            {
                cuePlayer.PlayOneShot(new CueTriggerEvent(data.Cue, source.transform.position));
            }
            else
            {
                cuePlayer.Play(new CueStartEvent(data.Cue, source));
            }
        }

        public override void Deactivate()
        {
            if (!data.OneShot)
            {
                cuePlayer.Stop(new CueStopEvent(data.Cue, source));
            } 
        }
    }
}