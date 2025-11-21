using System.Collections.Generic;
using UnityEngine;

namespace Acrcanoid.Core
{
    public interface IPoolable
    {
        bool IsActive { get; }
        void OnSpawned();
        void OnDespawned();
    }

    public sealed class ObjectPool<T> where T : Component, IPoolable
    {
        private readonly Stack<T> _pool = new();
        private readonly T _prefab;
        private readonly Transform _root;

        public ObjectPool(T prefab, int preloadAmount, Transform root)
        {
            _prefab = prefab;
            _root = root;

            Preload(preloadAmount);
        }

        private void Preload(int amount)
        {
            for (var i = 0; i < amount; i++)
            {
                var instance = Object.Instantiate(_prefab, _root);
                instance.gameObject.SetActive(false);
                _pool.Push(instance);
            }
        }

        public T Spawn(Vector3 position, Quaternion rotation)
        {
            T instance;
            //==
            if (_pool.Count > 0)
            {
                instance = _pool.Pop();
            }
            else
            {
                instance = Object.Instantiate(_prefab, _root);
            }

            Transform cachedTransform = instance.transform;
            cachedTransform.SetPositionAndRotation(position, rotation);

            if (!instance.gameObject.activeSelf)
            {
                instance.gameObject.SetActive(true);
            }

            instance.OnSpawned();
            return instance;
        }

        public void Recycle(T instance)
        {
            if (instance == null || !instance.IsActive)
            {
                return;
            }

            instance.OnDespawned();
            instance.gameObject.SetActive(false);
            _pool.Push(instance);
        }
    }
}