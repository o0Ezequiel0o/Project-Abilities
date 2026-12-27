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

        [SerializeField] private float duplicateOneShotCooldown = 0.1f;
        [SerializeField] private List<WwiseCueMap> cueMaps = new List<WwiseCueMap>();

        private readonly GameObjectPool<WwisePoolableAKGameObjFollow> akGameObjFollowPool = new GameObjectPool<WwisePoolableAKGameObjFollow>();
        private readonly GameObjectPool<WwisePoolableAKGameObjOneShot> akGameObjOneShotPool = new GameObjectPool<WwisePoolableAKGameObjOneShot>();

        private readonly Dictionary<GameObject, WwisePoolableAKGameObjFollow> followPoolableAKGameObjs = new Dictionary<GameObject, WwisePoolableAKGameObjFollow>();

        private Dictionary<AudioCue, WwiseCueBinding> cueMappings;

        private readonly List<CueCooldown> oneShotsOnCooldown = new List<CueCooldown>();

        private readonly struct CueCooldown
        {
            public readonly AudioCue cue;
            public readonly float removeTime;

            public CueCooldown(AudioCue cue, float removeTime)
            {
                this.cue = cue;
                this.removeTime = removeTime;

            }
        }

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
            akGameObjFollowPool.OnRelease -= OnReleaseFromPool;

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
            if (!TryGetValidPlayBinding(@event.audioCue, out WwiseCueBinding binding)) return;

            if (OneShotCueInCooldown(@event.audioCue)) return;

            WwisePoolableAKGameObjOneShot akGameObj = akGameObjOneShotPool.Get(wwiseAKGameObjectOneShotPrefab, transform);

            akGameObj.transform.position = @event.position;
            akGameObj.gameObject.SetActive(true);

            akGameObj.Play(@event.audioCue, binding.PlayEvent);
            oneShotsOnCooldown.Add(new CueCooldown(@event.audioCue, Time.unscaledTime + duplicateOneShotCooldown));
        }

        private void OnCueStartEvent(CueStartEvent @event)
        {
            if (@event.source == null || !TryGetValidPlayBinding(@event.audioCue, out WwiseCueBinding binding)) return;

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
            if (@event.source == null || !TryGetValidStopBinding(@event.audioCue, out WwiseCueBinding binding)) return;

            if (followPoolableAKGameObjs.TryGetValue(@event.source, out WwisePoolableAKGameObjFollow akGameObjFollow))
            {
                akGameObjFollow.Stop(@event.audioCue, binding.StopEvent);
            }
        }

        private bool TryGetValidPlayBinding(AudioCue cue, out WwiseCueBinding binding)
        {
            binding = default;

            if (cue == null || !cueMappings.TryGetValue(cue, out binding)) return false;

            if (binding.PlayEvent == null || !binding.PlayEvent.IsValid())
            {
                Debug.LogError($"AudioCue '{cue.name}' has no valid {nameof(binding.PlayEvent)} assigned.");
                return false;
            }

            return true;
        }

        private bool TryGetValidStopBinding(AudioCue cue, out WwiseCueBinding binding)
        {
            binding = default;
            if (cue == null || !cueMappings.TryGetValue(cue, out binding)) return false;

            if (binding.StopEvent == null || !binding.StopEvent.IsValid())
            {
                Debug.LogError($"AudioCue '{cue.name}' has no valid {nameof(binding.StopEvent)} assigned.");
                return false;
            }

            return true;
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

        private bool OneShotCueInCooldown(AudioCue cue)
        {
            for (int i = oneShotsOnCooldown.Count - 1; i >= 0; i--)
            {
                AudioCue foundCue = oneShotsOnCooldown[i].cue;

                if (Time.unscaledTime >= oneShotsOnCooldown[i].removeTime)
                {
                    oneShotsOnCooldown.RemoveAt(i);

                    if (foundCue == cue)
                    {
                        return false;
                    }
                }
                else if (foundCue == cue)
                {
                    return true;
                }
            }

            return false;
        }
    }
}