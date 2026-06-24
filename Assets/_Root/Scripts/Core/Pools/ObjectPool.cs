namespace _Root.Scripts.Core.Pools
{
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class ObjectPool<T> where T : Component, IPoolable
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Queue<T> _free = new();

        public ObjectPool(T prefab, Transform parent, int prewarm = 0)
        {
            _prefab = prefab;
            _parent = parent;

            for (int i = 0; i < prewarm; i++)
            {
                T instance = CreateInstance();
                instance.gameObject.SetActive(false);
                _free.Enqueue(instance);
            }
        }

        public T Get(bool withActivate = true)
        {
            T instance = _free.Count > 0 ? _free.Dequeue() : CreateInstance();
            instance.gameObject.SetActive(withActivate);
            instance.OnSpawned();
            return instance;
        }

        public void Release(T instance)
        {
            instance.OnDespawned();
            instance.gameObject.SetActive(false);
            _free.Enqueue(instance);
        }

        private T CreateInstance() => Object.Instantiate(_prefab, _parent);
    }
}