namespace _Root.Scripts.Effects.Burning
{
    using Damage;
    using Effects;
    using Spells.FireballSpell;
    using UnityEngine;

    public sealed class BurningEffectFactory
    {
        private readonly IEffectRunner _runner;

        public BurningEffectFactory(IEffectRunner runner) => _runner = runner;

        public void Apply(IDamageable target, Transform targetTransform, FireballSpellConfig config)
        {
            var effect = new BurningEffect(
                target,
                targetTransform,
                config.BurnDamagePerTick,
                config.BurnDuration,
                config.BurnTickInterval);

            _runner.Add(effect);
        }
    }
}