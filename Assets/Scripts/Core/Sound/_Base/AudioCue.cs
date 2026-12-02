using UnityEngine;
using Zeke.EventSystem;

namespace Zeke.SoundSystem
{
    [CreateAssetMenu(fileName = "new Audio Cue", menuName = "Audio/Audio Cue", order = 1)]
    public class AudioCue : ScriptableObject
    {
        public void Trigger(Vector3 position)
        {
            GlobalEventBus.Invoke(new CueTriggerEvent(this, position));
        }

        public void Play(GameObject source)
        {
            GlobalEventBus.Invoke(new CueStartEvent(this, source));
        }

        public void Stop(GameObject source)
        {
            GlobalEventBus.Invoke(new CueStopEvent(this, source));
        }
    }
}