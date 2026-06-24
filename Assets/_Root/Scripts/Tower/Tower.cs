namespace _Root.Scripts.Tower
{
    using System;
    using Damage;
    using Health;
    using Targets;
    using UnityEngine;

    public sealed class Tower : MonoBehaviour, IDamageable, ITarget
    {
        private Health _health;
        private IDamageNumberSpawner _damageNumbers;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDestroyed;

        public Transform Transform => transform;
        public bool IsAlive => _health.IsAlive;

        public void Initialize(TowerConfig config, IDamageNumberSpawner damageNumbers)
        {
            _damageNumbers = damageNumbers;
            _health = new Health(config.MaxHealth);

            _health.OnChanged += OnHealthOnChanged;
            _health.OnDied += OnDied;

            OnHealthChanged?.Invoke(_health.Current, _health.Max);
        }

        public void TakeDamage(float amount, Vector3 hitPoint)
        {
            if (!IsAlive)
                return;

            _health.Reduce(amount);
            _damageNumbers.Spawn(amount, transform.position, true);
        }

        private void OnHealthOnChanged(float current, float max) => OnHealthChanged?.Invoke(current, max);

        private void OnDied() => OnDestroyed?.Invoke();

        private void OnDestroy()
        {
            if (_health == null)
                return;

            _health.OnChanged -= OnHealthOnChanged;
            _health.OnDied -= OnDied;
        }
    }
}