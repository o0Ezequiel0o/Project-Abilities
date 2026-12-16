using System.Collections.Generic;
using UnityEngine;
using Zeke.EventSystem;
using Zeke.PoolableGameObjects;

namespace Zeke.SoundSystem
{
    public class WwiseCuePlayer : MonoBehaviour, ICuePlayer
    {
        [SerializeField] private WwisePoolableAKGameObjFollow wwiseAKGameObjectFollowPrefab;
        [SerializeField] private WwisePoolableAKGameObjOneShot wwiseAKGameObjectOneShotPrefab;

        [SerializeField] private List<WwiseCueMap> cueMaps = new List<WwiseCueMap>();

        private readonly GameObjectPool<WwisePoolableAKGameObjFollow> akGameObjFollowPool = new GameObjectPool<WwisePoolableAKGameObjFollow>();
        private readonly GameObjectPool<WwisePoolableAKGameObjOneShot> akGameObjOneShotPool = new GameObjectPool<WwisePoolableAKGameObjOneShot>();

        private readonly Dictionary<GameObject, WwisePoolableAKGameObjFollow> followPoolableAKGameObjs = new Dictionary<GameObject, WwisePoolableAKGameObjFollow>();

        private Dictionary<AudioCue, WwiseCueBinding> cueMappings;

        protected void Awake()
        {
            cueMappings = CreateCueMappings();
            akGameObjFollowPool.OnRelease += OnReleaseFromPool;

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

        private void OnReleaseFromPool(WwisePoolableAKGameObjFollow followPoolableAKGameObj)
        {
            followPoolableAKGameObjs.Remove(followPoolableAKGameObj.Source);
        }

        public void PlayOneShot(CueTriggerEvent @event) => OnCueTriggerEvent(@event);
        public void Play(CueStartEvent @event) => OnCueStartEvent(@event);
        public void Stop(CueStopEvent @event) => OnCueStopEvent(@event);

        private void OnCueTriggerEvent(CueTriggerEvent @event)
        {
            if (@event.audioCue == null) return;

            if (!cueMappings.TryGetValue(@event.audioCue, out WwiseCueBinding binding)) return;

            if (binding.PlayEvent == null || !binding.PlayEvent.IsValid())
            {
                Debug.LogError($"AudioCue '{@event.audioCue.name}' has no valid {nameof(binding.PlayEvent)} assigned.");
                return;
            }

            WwisePoolableAKGameObjOneShot akGameObj = akGameObjOneShotPool.Get(wwiseAKGameObjectOneShotPrefab, transform);

            akGameObj.transform.position = @event.position;
            akGameObj.gameObject.SetActive(true);

            akGameObj.Play(@event.audioCue, binding.PlayEvent);
        }

        private void OnCueStartEvent(CueStartEvent @event)
        {
            if (@event.source == null || @event.audioCue == null) return;

            if (!cueMappings.TryGetValue(@event.audioCue, out WwiseCueBinding binding)) return;

            if (binding.PlayEvent == null || !binding.PlayEvent.IsValid())
            {
                Debug.LogError($"AudioCue '{@event.audioCue.name}' has no valid {nameof(binding.PlayEvent)} assigned.");
                return;
            }

            if (!followPoolableAKGameObjs.TryGetValue(@event.source, out WwisePoolableAKGameObjFollow akGameObjFollow))
            {
                akGameObjFollow = akGameObjFollowPool.Get(wwiseAKGameObjectFollowPrefab, transform);
                followPoolableAKGameObjs.Add(@event.source, akGameObjFollow);

                akGameObjFollow.Source = @event.source;
                akGameObjFollow.transform.position = @event.source.transform.position;

                akGameObjFollow.gameObject.SetActive(true);
            }

            akGameObjFollow.Play(@event.audioCue, binding.PlayEvent);
        }

        private void OnCueStopEvent(CueStopEvent @event)
        {
            if (@event.source == null || @event.audioCue == null) return;

            if (!cueMappings.TryGetValue(@event.audioCue, out WwiseCueBinding binding)) return;

            if (binding.StopEvent == null || !binding.StopEvent.IsValid())
            {
                Debug.LogError($"AudioCue '{@event.audioCue.name}' has no valid {nameof(binding.StopEvent)} assigned.");
                return;
            }

            if (followPoolableAKGameObjs.TryGetValue(@event.source, out WwisePoolableAKGameObjFollow akGameObjFollow))
            {
                akGameObjFollow.Stop(@event.audioCue, binding.StopEvent);
            }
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