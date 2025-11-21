using System;
using System.Collections.Generic;

namespace Acrcanoid.Core
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new();

        public static void Register<T>(T service) where T : class
        {
            Services[typeof(T)] = service ?? throw new ArgumentNullException(nameof(service));
        }

        public static void Unregister<T>() where T : class
        {
            Services.Remove(typeof(T));
        }

        public static T Resolve<T>() where T : class
        {
            if (Services.TryGetValue(typeof(T), out var service) && service is T typed)
            {
                return typed;
            }

            throw new InvalidOperationException($"тип {typeof(T).Name} ServiceLocator.");
        }

        public static bool TryResolve<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out var resolved) && resolved is T typed)
            {
                service = typed;
                return true;
            }

            service = null;
            return false;
        }

        public static void Clear()
        {
            Services.Clear();
        }
    }
}