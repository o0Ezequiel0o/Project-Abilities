using System;
using System.Collections.Generic;

namespace Zeke.EventSystem
{
    public interface IEvent { }

    public interface IEventBus
    {
        public void Subscribe<T>(Action<T> callback, int priority = 0) where T : IEvent;

        public void Unsubscribe<T>(Action<T> callback) where T : IEvent;

        public void Invoke<T>(T eventData) where T : IEvent;
    }

    public sealed class EventBus : IEventBus, IDisposable
    {
        private readonly Dictionary<Type, IEventChannel> channels = new(16);

        public void Subscribe<T>(Action<T> callback, int priority = 0) where T : IEvent
        {
            GetOrCreateChannel<T>().Subscribe(callback, priority);
        }

        public void Unsubscribe<T>(Action<T> callback) where T : IEvent
        {
            if (channels.TryGetValue(typeof(T), out IEventChannel channel))
            {
                ((EventChannel<T>)channel).Unsubscribe(callback);
            }
        }

        public void Invoke<T>(T eventData) where T : IEvent
        {
            if (channels.TryGetValue(typeof(T), out IEventChannel channel))
            {
                ((EventChannel<T>)channel).Invoke(eventData);
            }
        }

        public void Dispose()
        {
            foreach (IEventChannel channel in channels.Values)
            {
                channel.Clear();
            }
            channels.Clear();
        }

        private EventChannel<T> GetOrCreateChannel<T>() where T : IEvent
        {
            Type type = typeof(T);

            if (!channels.TryGetValue(type, out IEventChannel channel))
            {
                channel = new EventChannel<T>();
                channels.Add(type, channel);
            }

            return (EventChannel<T>)channel;
        }
    }
}