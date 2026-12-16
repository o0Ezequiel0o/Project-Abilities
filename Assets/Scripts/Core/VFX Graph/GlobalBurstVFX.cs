using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.VFX;

namespace Zeke.VFX
{
    public abstract class GlobalBurstVFX : MonoBehaviour
    {
        [SerializeField] protected VisualEffect visualEffect;
        [SerializeField] protected int maxHitsPerFrame = 256;

        [Header("Properties")]
        [SerializeField] protected string bufferProperty = "buffer";
        [SerializeField] protected string countProperty = "spawnCount";
        [SerializeField] protected string burstEventName = "onBurst";

        protected int bufferId;
        protected int countId;
        protected int burstEventId;

        protected virtual void Awake()
        {
            bufferId = Shader.PropertyToID(bufferProperty);
            countId = Shader.PropertyToID(countProperty);
            burstEventId = Shader.PropertyToID(burstEventName);

            ValidateGlobalProperties();
        }

        private void ValidateGlobalProperties()
        {
            List<string> events = new List<string>();
            visualEffect.visualEffectAsset.GetEvents(events);

            if (!visualEffect.HasGraphicsBuffer(bufferId)) ThrowMissingPropertyMessage("graphicsBuffer", bufferProperty);
            if (!visualEffect.HasInt(countId)) ThrowMissingPropertyMessage("int", countProperty);
            if (!events.Contains(burstEventName)) ThrowMissingPropertyMessage("event", burstEventName);
        }

        private void ThrowMissingPropertyMessage(string type, string propertyName)
        {
            throw new System.Exception($"Global Burst '{name}' is missing a '{propertyName}' ({type}).");
        }
    }

    public abstract class GlobalBurstVFX<TData> : GlobalBurstVFX where TData : unmanaged
    {
        private GraphicsBuffer buffer;
        private readonly List<TData> pending = new List<TData>();

        private void OnEnable()
        {
            buffer = new GraphicsBuffer(
                GraphicsBuffer.Target.Structured,
                maxHitsPerFrame,
                Marshal.SizeOf<TData>()
            );
            visualEffect.SetGraphicsBuffer(bufferId, buffer);
        }

        private void OnDisable()
        {
            buffer?.Release();
            buffer = null;
            pending.Clear();
        }

        protected void Enqueue(in TData data)
        {
            if (pending.Count < maxHitsPerFrame)
            {
                pending.Add(data);
            }
        }

        private void LateUpdate()
        {
            int count = pending.Count;
            if (count == 0) return;

            buffer.SetData(pending, 0, 0, count);
            visualEffect.SetInt(countId, count);
            visualEffect.SendEvent(burstEventId);
            pending.Clear();
        }
    }
}