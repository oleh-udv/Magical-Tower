namespace _Root.Scripts.Enemies.Spawn
{
    using System.Collections.Generic;
    using Core.Pools;
    using Damage;
    using Registries;
    using Targets;
    using UnityEngine;

    public sealed class EnemyFactory
    {
        private readonly ITarget _target;
        private readonly IEnemyRegistry _registry;
        private readonly IDamageNumberSpawner _damageNumbers;
        private readonly Transform _parent;
        private readonly Dictionary<EnemyConfig, ObjectPool<Enemy>> _pools = new();

        public EnemyFactory(ITarget target, IEnemyRegistry registry,
            IDamageNumberSpawner damageNumbers, Transform parent)
        {
            _target = target;
            _registry = registry;
            _damageNumbers = damageNumbers;
            _parent = parent;
        }

        public Enemy Create(EnemyConfig config, Vector3 position)
        {
            ObjectPool<Enemy> pool = GetPool(config);
            Enemy enemy = pool.Get();
            enemy.Initialize(config, _target, _damageNumbers);
            enemy.Died += OnEnemyDied;
            enemy.Spawn(position);
            _registry.Register(enemy);
            return enemy;
        }

        private void OnEnemyDied(Enemy enemy)
        {
            enemy.Died -= OnEnemyDied;
            _registry.Unregister(enemy);
            GetPool(enemy.Config).Release(enemy);
        }

        private ObjectPool<Enemy> GetPool(EnemyConfig config)
        {
            if (!_pools.TryGetValue(config, out ObjectPool<Enemy> pool))
            {
                pool = new ObjectPool<Enemy>(config.Prefab, _parent, 10);
                _pools.Add(config, pool);
            }

            return pool;
        }
    }
}