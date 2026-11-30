using UnityEngine;
using Zeke.EventSystem;

namespace Zeke.SoundSystem
{
    public readonly struct CueTriggerEvent : IGlobalEvent
    {
        public readonly AudioCue audioCue;
        public readonly Vector3 position;

        public CueTriggerEvent(AudioCue audioCue, Vector3 position)
        {
            this.audioCue = audioCue;
            this.position = position;
        }
    }

    public readonly struct CueStartEvent : IGlobalEvent
    {
        public readonly AudioCue audioCue;
        public readonly GameObject source;

        public CueStartEvent(AudioCue audioCue, GameObject source)
        {
            this.audioCue = audioCue;
            this.source = source;
        }
    }

    public readonly struct CueStopEvent : IGlobalEvent
    {
        public readonly AudioCue audioCue;
        public readonly GameObject source;

        public CueStopEvent(AudioCue audioCue, GameObject source)
        {
            this.audioCue = audioCue;
            this.source = source;
        }
    }
}