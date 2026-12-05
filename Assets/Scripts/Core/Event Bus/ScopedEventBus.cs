using System;

namespace Zeke.EventSystem
{
    public abstract class ScopedEventBus : IEventBus, IDisposable
    {
        private readonly EventBus eventBus = new();

        public void Subscribe<T>(Action<T> callback, int priority = 0) where T : IEvent
        {
            eventBus.Subscribe(callback, priority);
        }

        public void Unsubscribe<T>(Action<T> callback) where T : IEvent
        {
            eventBus.Unsubscribe(callback);
        }

        public void Invoke<T>(T eventData) where T : IEvent
        {
            eventBus.Invoke(eventData);
        }

        public void Dispose()
        {
            eventBus.Dispose();
        }
    }
}