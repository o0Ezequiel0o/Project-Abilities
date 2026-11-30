using UnityEngine;
using System;

namespace Zeke.SoundSystem
{
    [Serializable]
    public struct WwiseCueBinding
    {
        [SerializeField] private AK.Wwise.Event playEvent;

        [Space]

        [SerializeField] private AK.Wwise.Event stopEvent;

        public readonly AK.Wwise.Event PlayEvent => playEvent;
        public readonly AK.Wwise.Event StopEvent => stopEvent;
    }
}