namespace _Root.Scripts.Spells.BarrageSpell
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Configs/Spells/Barrage", fileName = "BarrageSpellConfig")]
    public sealed class BarrageSpellConfig : SpellConfig
    {
        [SerializeField] private BarrageProjectile projectilePrefab;
        [SerializeField] private float arcHeight = 3f;

        public BarrageProjectile ProjectilePrefab => projectilePrefab;
        public float ArcHeight => arcHeight;

        public override ISpell CreateSpell(SpellDependencies deps) => new BarrageSpell(this, deps);
    }
}