using System;

namespace Project.Core.Events
{
    /// <summary>
    /// Typed publish/subscribe bus. Inter-system communication goes through here.
    /// Event types are struct to avoid GC pressure.
    /// </summary>
    public interface IEventBus
    {
        void Publish<T>(T evt) where T : struct;
        void Subscribe<T>(Action<T> handler) where T : struct;
        void Unsubscribe<T>(Action<T> handler) where T : struct;
    }
}
