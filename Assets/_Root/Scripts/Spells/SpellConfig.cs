namespace _Root.Scripts.Spells
{
    using UnityEngine;

    public abstract class SpellConfig : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;
        [SerializeField] private float cooldown = 2f;
        [SerializeField] private float damage = 5f;
        [SerializeField] private float projectileSpeed = 12f;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public float Cooldown => cooldown;
        public float Damage => damage;
        public float ProjectileSpeed => projectileSpeed;

        public abstract ISpell CreateSpell(SpellDependencies deps);
    }
}