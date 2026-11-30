using System.Collections.Generic;
using UnityEngine;

namespace Zeke.SoundSystem
{
    [CreateAssetMenu(fileName = "Audio Cue Map", menuName = "Audio/Audio Cue Map", order = 2)]
    public class WwiseCueMap : ScriptableObject
    {
        [SerializeField] private Dictionary<AudioCue, WwiseCueBinding> bindings = new Dictionary<AudioCue, WwiseCueBinding>();

        public IReadOnlyDictionary<AudioCue, WwiseCueBinding> Bindings => bindings;
    }
}