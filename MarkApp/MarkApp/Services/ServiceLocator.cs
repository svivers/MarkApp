using System;
using System.Collections.Generic;

namespace MarkApp.Services
{
    public class ServiceLocator
    {
        private static ServiceLocator? s_instance;
        private readonly Dictionary<Type, IService> m_services;

        private ServiceLocator()
        {
            m_services = new Dictionary<Type, IService>();
        }

        public static ServiceLocator Instance
        {
            get
            {
                if (s_instance == null)
                    s_instance = new ServiceLocator();

                return s_instance;
            }
        }

        public T Get<T>() where T : IService
        {
            if (!m_services.TryGetValue(typeof(T), out IService? service))
                throw new InvalidOperationException($"Service of type: {typeof(T)} is not added");

            return (T)service;
        }

        public void Add<T>(T service) where T : IService
        {
            if (!m_services.TryAdd(typeof(T), service))
                throw new InvalidOperationException($"Already has service of this type: {typeof(T)}");
        }

        public void Remove<T>()
        {
            if (!m_services.ContainsKey(typeof(T)))
                throw new InvalidOperationException($"Service of type: {typeof(T)} is not added");

            m_services.Remove(typeof(T));
        }
    }
}
