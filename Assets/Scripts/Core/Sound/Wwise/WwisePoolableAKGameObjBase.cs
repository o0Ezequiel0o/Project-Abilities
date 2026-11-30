using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.PoolableGameObjects;

namespace Zeke.SoundSystem
{
    [RequireComponent(typeof(AkGameObj))]
    public abstract class WwisePoolableAKGameObjBase : MonoBehaviour, IPoolableGameObjectConfirmator, IPoolableGameObjectListener
    {
        public event Action<IPoolableGameObjectConfirmator> PoolableReady;
        public event Action<IPoolableGameObjectConfirmator> PoolableBusy;

        protected void InvokePoolableBusy() => PoolableBusy?.Invoke(this);

        protected readonly Dictionary<uint, AudioCue> playingIDToCue = new Dictionary<uint, AudioCue>(4);

        protected const uint EndOfEventFlag = (uint)AkCallbackType.AK_EndOfEvent;

        protected bool poolingReady = false;

        public virtual void OnSentToPool() { }

        public virtual void OnRetrievedFromPool()
        {
            poolingReady = false;
        }

        public virtual uint Play(AudioCue cue, AK.Wwise.Event wwiseEvent)
        {
            uint playingID = wwiseEvent.Post(gameObject, EndOfEventFlag, OnSoundFinished);

            if (playingID != AkUnitySoundEngine.AK_INVALID_PLAYING_ID)
            {
                playingIDToCue[playingID] = cue;
                MarkBusy();

            }
            else if (playingIDToCue.Count == 0)
            {
                MarkReadyToPool();
            }

            return playingID;
        }

        public virtual void Stop(uint playingID)
        {
            AkUnitySoundEngine.StopPlayingID(playingID);
        }

        public virtual void Stop(AudioCue cue, AK.Wwise.Event stopEvent)
        {
            stopEvent.Post(gameObject);
        }

        protected virtual void OnSoundFinished(object cookie, AkCallbackType callbackType, AkCallbackInfo callbackInfo)
        {
            if (callbackInfo is AkEventCallbackInfo eventInfo && playingIDToCue.Remove(eventInfo.playingID, out AudioCue cue))
            {
                if (playingIDToCue.Count == 0)
                {
                    MarkReadyToPool();
                }
            }
        }

        protected virtual void OnDestroy()
        {
            AkUnitySoundEngine.CancelEventCallbackGameObject(gameObject);

            foreach (uint playingID in playingIDToCue.Keys)
            {
                AkUnitySoundEngine.StopPlayingID(playingID);
            }

            playingIDToCue.Clear();
        }

        protected void MarkReadyToPool()
        {
            if (poolingReady) return;
            PoolableReady?.Invoke(this);
            poolingReady = true;
        }

        protected void MarkBusy()
        {
            if (!poolingReady) return;
            PoolableBusy?.Invoke(this);
            poolingReady = false;
        }
    }
}