namespace _Root.Scripts.Spells.FireballSpell
{
    using Damage;
    using Effects.Burning;
    using UnityEngine;

    public sealed class FireballProjectile : ProjectileBase
    {
        private Vector3 _direction;
        private FireballSpellConfig _config;
        private BurningEffectFactory _burningFactory;
        private float _groundY;
        private bool _flying;

        public void Launch(Vector3 origin, Vector3 direction, FireballSpellConfig config,
            BurningEffectFactory burningFactory, float groundY)
        {
            transform.position = origin;
            _direction = direction.normalized;
            _config = config;
            _burningFactory = burningFactory;
            _groundY = groundY;
            _flying = true;
        }

        private void Update()
        {
            if (!_flying) return;

            transform.position += _direction * (Speed * Time.deltaTime);

            if (transform.position.y <= _groundY)
                Explode(transform.position);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_flying) return;
            if (other.GetComponent<IDamageable>() != null)
                Explode(transform.position);
        }

        private void Explode(Vector3 point)
        {
            _flying = false;

            Collider[] hits = Physics.OverlapSphere(point, _config.ExplosionRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].TryGetComponent(out IDamageable damageable) && damageable.IsAlive)
                {
                    damageable.TakeDamage(Damage, hits[i].transform.position);
                    _burningFactory.Apply(damageable, hits[i].transform, _config);
                }
            }

            Release();
        }

        public override void OnDespawned() => _flying = false;
    }
}