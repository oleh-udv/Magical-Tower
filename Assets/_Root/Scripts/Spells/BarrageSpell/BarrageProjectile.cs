namespace _Root.Scripts.Spells.BarrageSpell
{
    using Damage;
    using Targets;
    using UnityEngine;

    public sealed class BarrageProjectile : ProjectileBase
    {
        private Vector3 _start;
        private Vector3 _targetPosition;
        private IDamageable _damageable;
        private ITarget _target;
        private float _arcHeight;
        private float _progress;
        private float _flightTime;
        private bool _flying;

        public void Launch(Vector3 origin, ITarget target, float arcHeight)
        {
            transform.position = origin;
            _start = origin;
            _target = target;
            _targetPosition = target.Transform.position;
            _arcHeight = arcHeight;
            _progress = 0f;
            _flightTime = Mathf.Max(0.1f, Vector3.Distance(origin, _targetPosition) / Speed);
            _flying = true;
        }

        private void Update()
        {
            if (!_flying)
                return;

            if (_target?.IsAlive == true)
                _targetPosition = _target.Transform.position;

            _progress += Time.deltaTime / _flightTime;

            Vector3 flat = Vector3.Lerp(_start, _targetPosition, _progress);
            float arc = _arcHeight * Mathf.Sin(_progress * Mathf.PI);

            transform.position = flat + Vector3.up * arc;

            if (_progress >= 1f)
                Impact();
        }

        private void Impact()
        {
            _flying = false;

            if (_target?.IsAlive == true && _target is IDamageable damageable)
                damageable.TakeDamage(Damage, _target.Transform.position);

            Release();
        }

        public override void OnDespawned() => _flying = false;
    }
}