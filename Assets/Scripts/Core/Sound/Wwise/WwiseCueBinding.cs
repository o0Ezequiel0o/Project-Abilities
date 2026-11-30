using UnityEngine;
using System;

//TODO: float -> AK.Wwise.Event

namespace Zeke.SoundSystem
{
    [Serializable]
    public struct WwiseCueBinding
    {
        [SerializeField] private float playEvent;
        [SerializeField] private float stopEvent;

        public readonly float PlayEvent => playEvent;
        public readonly float StopEvent => stopEvent;

        //public readonly bool HasPlayEvent => playEvent != null && playEvent.IsValid();
        //public readonly bool HasStopEvent => stopEvent != null && stopEvent.IsValid();
    }
}