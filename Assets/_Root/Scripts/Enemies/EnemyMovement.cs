namespace _Root.Scripts.Enemies
{
    using UnityEngine;

    public sealed class EnemyMovement
    {
        private readonly Transform _self;
        private readonly Transform _target;
        private readonly float _speed;

        public EnemyMovement(Transform self, Transform target, float speed)
        {
            _self = self;
            _target = target;
            _speed = speed;
        }

        public bool Tick(float deltaTime, float stoppingDistance)
        {
            Vector3 toTarget = _target.position - _self.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude <= stoppingDistance * stoppingDistance)
                return true;

            _self.position += toTarget.normalized * (_speed * deltaTime);
            return false;
        }
    }
}