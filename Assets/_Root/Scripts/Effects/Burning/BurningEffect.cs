namespace _Root.Scripts.Effects.Burning
{
    using Damage;
    using UnityEngine;

    public sealed class BurningEffect : IEffect
    {
        private readonly IDamageable _target;
        private readonly Transform _targetTransform;
        private readonly float _damagePerTick;
        private readonly float _tickInterval;
        private readonly float _duration;

        private float _elapsed;
        private float _tickTimer;

        public bool IsFinished { get; private set; }

        public BurningEffect(IDamageable target, Transform targetTransform,
            float damagePerTick, float duration, float tickInterval)
        {
            _target = target;
            _targetTransform = targetTransform;
            _damagePerTick = damagePerTick;
            _duration = duration;
            _tickInterval = tickInterval;
            _tickTimer = tickInterval;
        }

        public void Tick(float deltaTime)
        {
            if (IsFinished) return;

            if (_target is not { IsAlive: true })
            {
                IsFinished = true;
                return;
            }

            _elapsed += deltaTime;
            _tickTimer -= deltaTime;

            if (_tickTimer <= 0f)
            {
                _tickTimer += _tickInterval;
                _target.TakeDamage(_damagePerTick, _targetTransform.position);
            }

            if (_elapsed >= _duration)
                IsFinished = true;
        }
    }
}