namespace _Root.Scripts.Enemies.Registries
{
    using System.Collections.Generic;
    using Targets;
    using UnityEngine;

    public sealed class EnemyRegistry : IEnemyRegistry
    {
        private readonly List<ITarget> _enemies = new();
        private readonly List<ITarget> _buffer = new();
        public IReadOnlyList<ITarget> ActiveEnemies => _enemies;

        public void Register(ITarget enemy) => _enemies.Add(enemy);
        public void Unregister(ITarget enemy) => _enemies.Remove(enemy);

        public ITarget GetRandom()
        {
            if (_enemies.Count == 0)
                return null;

            return _enemies[Random.Range(0, _enemies.Count)];
        }

        public IEnumerable<ITarget> GetVisible(Camera camera)
        {
            foreach (var enemy in _enemies)
            {
                if (!enemy.IsAlive)
                    continue;

                if (IsVisible(camera, enemy.Transform.position))
                    yield return enemy;
            }
        }
        
        public ITarget GetRandomInRadius(Vector3 center, float radius)
        {
            _buffer.Clear();
            float sqrRadius = radius * radius;

            for (int i = 0; i < _enemies.Count; i++)
            {
                ITarget enemy = _enemies[i];
                if (!enemy.IsAlive) continue;

                if ((enemy.Transform.position - center).sqrMagnitude <= sqrRadius)
                    _buffer.Add(enemy);
            }

            if (_buffer.Count == 0) return null;
            return _buffer[Random.Range(0, _buffer.Count)];
        }

        public void DeactivateAll()
        {
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i] is Enemy enemy)
                    enemy.Deactivate();
            }
        }

        private bool IsVisible(Camera camera, Vector3 worldPosition)
        {
            Vector3 vp = camera.WorldToViewportPoint(worldPosition);
            return vp.z > 0f
                   && vp.x is >= 0f and <= 1f
                   && vp.y is >= 0f and <= 1f;
        }
    }
}