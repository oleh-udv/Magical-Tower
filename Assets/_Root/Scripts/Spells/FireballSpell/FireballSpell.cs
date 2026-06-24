namespace _Root.Scripts.Spells.FireballSpell
{
    using Targets;
    using UnityEngine;

    public sealed class FireballSpell : SpellBase
    {
        private readonly FireballSpellConfig _config;

        public FireballSpell(FireballSpellConfig config, SpellDependencies dependencies) : base(config, dependencies)
        {
            _config = config;
        }

        protected override bool Cast()
        {
            Vector3 origin = Dependencies.CastOrigin.position;

            ITarget target = Dependencies.EnemyRegistry.GetRandomInRadius(origin, _config.TargetingRadius);
            
            if (target == null) 
                return false;

            Vector3 direction = (target.Transform.position - origin).normalized;

            FireballProjectile projectile =
                Dependencies.ProjectileFactory.Create(_config.ProjectilePrefab, _config.Damage, _config.ProjectileSpeed);

            projectile.Launch(origin, direction, _config, Dependencies.BurningEffectFactory, Dependencies.GroundY);
            
            return true;
        }
    }
}