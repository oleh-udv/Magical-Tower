namespace _Root.Scripts.Spells.BarrageSpell
{
    using Targets;
    using UnityEngine;

    public sealed class BarrageSpell : SpellBase
    {
        private readonly BarrageSpellConfig _config;

        public BarrageSpell(BarrageSpellConfig config, SpellDependencies dependencies) : base(config, dependencies)
        {
            _config = config;
        }

        protected override bool Cast()
        {
            bool launchedAny = false;
            Vector3 origin = Dependencies.CastOrigin.position;

            foreach (ITarget target in Dependencies.EnemyRegistry.GetVisible(Dependencies.Camera))
            {
                BarrageProjectile projectile =
                    Dependencies.ProjectileFactory.Create(_config.ProjectilePrefab, _config.Damage,
                        _config.ProjectileSpeed);

                projectile.Launch(origin, target, _config.ArcHeight);
                launchedAny = true;
            }

            return launchedAny;
        }
    }
}