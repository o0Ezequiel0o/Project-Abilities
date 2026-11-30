using System.Collections.Generic;
using UnityEngine;
using Zeke.EventSystem;

namespace Zeke.SoundSystem
{
    public class WwiseCuePlayer : GameService<WwiseCuePlayer>
    {
        [SerializeField] private List<WwiseCueMap> cueMaps = new List<WwiseCueMap>();

        private Dictionary<AudioCue, WwiseCueBinding> cueMappings;

        protected override void InitializeService()
        {
            cueMappings = CreateCueMappings();

            GlobalEventBus.Subscribe<CueTriggerEvent>(OnCueTriggerEvent);
            GlobalEventBus.Subscribe<CueStartEvent>(OnCueStartEvent);
            GlobalEventBus.Subscribe<CueStopEvent>(OnCueStopEvent);
        }

        private void OnDestroy()
        {
            GlobalEventBus.Unsubscribe<CueTriggerEvent>(OnCueTriggerEvent);
            GlobalEventBus.Unsubscribe<CueStartEvent>(OnCueStartEvent);
            GlobalEventBus.Unsubscribe<CueStopEvent>(OnCueStopEvent);
        }

        private void OnCueTriggerEvent(CueTriggerEvent @event)
        {

        }

        private void OnCueStartEvent(CueStartEvent @event)
        {

        }

        private void OnCueStopEvent(CueStopEvent @event)
        {

        }

        private Dictionary<AudioCue, WwiseCueBinding> CreateCueMappings()
        {
            Dictionary<AudioCue, WwiseCueBinding> cueMap = new Dictionary<AudioCue, WwiseCueBinding> ();

            for (int i = 0; i < cueMaps.Count; i++)
            {
                foreach (KeyValuePair<AudioCue, WwiseCueBinding> pairs in cueMaps[i].Bindings)
                {
                    if (cueMap.ContainsKey(pairs.Key))
                    {
                        throw new System.Exception($"Key collision ({pairs.Key.name}) between {cueMaps[i].name} and {GetPreviousCueLoaded(i, pairs.Key)}.");
                    }

                    cueMap.Add(pairs.Key, pairs.Value);
                }
            }

            return cueMap;
        }

        private string GetPreviousCueLoaded(int index, AudioCue cue)
        {
            for (int i = index - 1; i >= 0; i--)
            {
                if (cueMaps[i].Bindings.ContainsKey(cue))
                {
                    return cueMaps[i].name;
                }
            }

            return null;
        }
    }
}