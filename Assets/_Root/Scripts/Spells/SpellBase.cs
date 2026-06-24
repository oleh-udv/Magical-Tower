namespace _Root.Scripts.Spells
{
    using UnityEngine;

    public abstract class SpellBase : ISpell
    {
        protected readonly SpellDependencies Dependencies;
        private float _cooldownRemaining;

        public SpellConfig Config { get; }
        public bool IsReady => _cooldownRemaining <= 0f;

        public float CooldownNormalized =>
            Config.Cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(_cooldownRemaining / Config.Cooldown);

        protected SpellBase(SpellConfig config, SpellDependencies dependencies)
        {
            Config = config;
            Dependencies = dependencies;
        }

        public void TryCast()
        {
            if (!IsReady || !Cast())
                return;

            _cooldownRemaining = Config.Cooldown;
        }

        public void Tick(float deltaTime)
        {
            if (_cooldownRemaining > 0f)
                _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - deltaTime);
        }

        public virtual void Dispose()
        {
        }

        protected abstract bool Cast();
    }
}