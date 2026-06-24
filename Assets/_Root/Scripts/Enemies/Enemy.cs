namespace _Root.Scripts.Enemies
{
    using System;
    using Core.Pools;
    using Damage;
    using Health;
    using Targets;
    using UnityEngine;

    [RequireComponent(typeof(Collider))]
    public sealed class Enemy : MonoBehaviour, IDamageable, ITarget, IPoolable
    {
        [SerializeField] private Transform visual;

        private const float StoppingDistance = 1.5f;

        private EnemyConfig _config;
        private Health _health;
        private EnemyMovement _movement;
        private ITarget _tower;
        private IDamageNumberSpawner _damageNumbers;

        private float _attackTimer;
        private bool _reachedTower;
        private bool _active;

        public event Action<Enemy> Died;

        public Transform Transform => transform;
        public bool IsAlive => _health.IsAlive;
        public EnemyConfig Config => _config;

        public void Initialize(EnemyConfig config, ITarget tower, IDamageNumberSpawner damageNumbers)
        {
            _config = config;
            _tower = tower;
            _damageNumbers = damageNumbers;
        }

        public void Spawn(Vector3 position)
        {
            transform.position = position;
            
            if (visual != null)
                visual.localScale = Vector3.one * _config.Scale;

            _health = new Health(_config.Health);
            _health.OnDied += OnDied;
            _movement = new EnemyMovement(transform, _tower.Transform, _config.MoveSpeed);
            _attackTimer = 0f;
            _reachedTower = false;
            _active = true;
        }

        public void TakeDamage(float amount, Vector3 hitPoint)
        {
            if (!IsAlive)
                return;

            _health.Reduce(amount);
            _damageNumbers.Spawn(amount, hitPoint, false);
        }

        public void Deactivate() => _active = false;

        private void Update()
        {
            if (!_active || !IsAlive)
                return;

            var deltaTime = Time.deltaTime;

            if (!_reachedTower)
            {
                _reachedTower = _movement.Tick(deltaTime, StoppingDistance);
                return;
            }

            _attackTimer -= deltaTime;
            if (_attackTimer <= 0f && _tower.IsAlive)
            {
                _attackTimer = _config.AttackInterval;
                if (_tower is IDamageable damageable)
                    damageable.TakeDamage(_config.Damage, _tower.Transform.position);
            }
        }

        private void OnDied()
        {
            _active = false;

            if (_health != null)
                _health.OnDied -= OnDied;

            Died?.Invoke(this);
        }

        public void OnSpawned()
        {
        }

        public void OnDespawned()
        {
            _active = false;
            if (_health != null) _health.OnDied -= OnDied;
            Died = null;
        }
    }
}
