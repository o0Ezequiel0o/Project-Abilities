using UnityEngine;
using Zeke.SoundSystem;
using System;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class PlaySoundData : AbilityModuleData
    {
        [field: SerializeField] public AudioCue Cue { get; private set; }
        [field: SerializeField] public bool OneShot { get; private set; }

        public override string Key => "playSound";

        public override AbilityModule CreateModule()
        {
            return new PlaySound(this);
        }
    }
}