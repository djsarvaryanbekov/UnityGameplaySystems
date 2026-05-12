using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Events
{
    /// <summary>
    /// Default IEventBus implementation. Subscribers MUST call Unsubscribe in OnDisable/OnDestroy.
    /// To match Subscribe/Unsubscribe, store the delegate in a field — method group conversions
    /// create new delegate instances at each call site.
    /// </summary>
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, Delegate> _handlers = new();

        public void Publish<T>(T evt) where T : struct
        {
            if (!_handlers.TryGetValue(typeof(T), out var d)) return;
            if (d is Action<T> typed)
            {
                // Snapshot via GetInvocationList so a handler can unsubscribe mid-publish without corruption.
                foreach (var sub in typed.GetInvocationList())
                {
                    try { ((Action<T>)sub).Invoke(evt); }
                    catch (Exception e) { Debug.LogException(e); }
                }
            }
        }

        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) return;
            _handlers.TryGetValue(typeof(T), out var existing);
            _handlers[typeof(T)] = (Action<T>)existing + handler;
        }

        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) return;
            if (!_handlers.TryGetValue(typeof(T), out var existing)) return;
            var updated = (Action<T>)existing - handler;
            if (updated == null) _handlers.Remove(typeof(T));
            else _handlers[typeof(T)] = updated;
        }
    }
}
