namespace _Root.Scripts.Spells
{
    public interface ISpell : ISpellTickable
    {
        SpellConfig Config { get; }
        bool IsReady { get; }
        float CooldownNormalized { get; }
        void TryCast();
        void Dispose();
    }
}