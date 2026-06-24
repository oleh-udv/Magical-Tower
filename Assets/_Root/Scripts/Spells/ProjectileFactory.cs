namespace _Root.Scripts.Spells
{
    using System.Collections.Generic;
    using Core.Pools;
    using UnityEngine;

    public sealed class ProjectileFactory
    {
        private readonly Transform _parent;
        private readonly Dictionary<ProjectileBase, ObjectPool<ProjectileBase>> _pools = new();

        public ProjectileFactory(Transform parent) => _parent = parent;

        public T Create<T>(T prefab, float damage, float speed) where T : ProjectileBase
        {
            ObjectPool<ProjectileBase> pool = GetPool(prefab);
            ProjectileBase projectile = pool.Get();
            projectile.Configure(damage, speed, p => pool.Release(p));
            return (T)projectile;
        }

        private ObjectPool<ProjectileBase> GetPool(ProjectileBase prefab)
        {
            if (!_pools.TryGetValue(prefab, out ObjectPool<ProjectileBase> pool))
            {
                pool = new ObjectPool<ProjectileBase>(prefab, _parent, 10);
                _pools.Add(prefab, pool);
            }

            return pool;
        }
    }
}