namespace _Root.Scripts.Spells
{
    using Damage;
    using Effects.Burning;
    using Enemies.Registries;
    using UnityEngine;

    public sealed class SpellDependencies
    {
        public IEnemyRegistry EnemyRegistry { get; }
        public Camera Camera { get; }
        public Transform CastOrigin { get; }
        public ProjectileFactory ProjectileFactory { get; }
        public IDamageNumberSpawner DamageNumbers { get; }
        public BurningEffectFactory BurningEffectFactory { get; }
        public float GroundY { get; }

        public SpellDependencies(IEnemyRegistry enemyRegistry, Camera camera, Transform castOrigin,
            ProjectileFactory projectileFactory, IDamageNumberSpawner damageNumbers,
            BurningEffectFactory burningEffectFactory, float groundY)
        {
            EnemyRegistry = enemyRegistry;
            Camera = camera;
            CastOrigin = castOrigin;
            ProjectileFactory = projectileFactory;
            DamageNumbers = damageNumbers;
            BurningEffectFactory = burningEffectFactory;
            GroundY = groundY;
        }
    }
}