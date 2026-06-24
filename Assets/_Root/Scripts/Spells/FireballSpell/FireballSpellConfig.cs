namespace _Root.Scripts.Spells.FireballSpell
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Configs/Spells/Fireball", fileName = "FireballSpellConfig")]
    public sealed class FireballSpellConfig : SpellConfig
    {
        [SerializeField] private FireballProjectile projectilePrefab;
        [SerializeField] private float targetingRadius = 10f;
        [SerializeField] private float explosionRadius = 3f;
        [SerializeField] private float burnDamagePerTick = 1f;
        [SerializeField] private float burnDuration = 3f;
        [SerializeField] private float burnTickInterval = 0.5f;

        public FireballProjectile ProjectilePrefab => projectilePrefab;
        public float TargetingRadius => targetingRadius;
        public float ExplosionRadius => explosionRadius;
        public float BurnDamagePerTick => burnDamagePerTick;
        public float BurnDuration => burnDuration;
        public float BurnTickInterval => burnTickInterval;

        public override ISpell CreateSpell(SpellDependencies deps) => new FireballSpell(this, deps);
    }
}