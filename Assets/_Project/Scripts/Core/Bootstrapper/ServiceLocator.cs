using System;
using System.Collections.Generic;

namespace Project.Core
{
    /// <summary>
    /// Type-keyed registry of game services. Populated by GameBootstrapper at scene start.
    /// Intentionally minimal: no scoping, no lifetimes, no auto-resolve.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new();

        public static void Register<T>(T service) where T : class
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            _services[typeof(T)] = service;
        }

        public static T Get<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out var s)) return (T)s;
            throw new InvalidOperationException(
                $"Service of type {typeof(T).Name} is not registered. Check GameBootstrapper.");
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            if (_services.TryGetValue(typeof(T), out var s)) { service = (T)s; return true; }
            service = null;
            return false;
        }

        public static void Clear() => _services.Clear();
    }
}
