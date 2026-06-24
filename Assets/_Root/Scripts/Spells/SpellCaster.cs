namespace _Root.Scripts.Spells
{
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class SpellCaster : MonoBehaviour
    {
        private readonly List<ISpell> _spells = new();
        public IReadOnlyList<ISpell> Spells => _spells;
        public void AddSpell(ISpell spell) => _spells.Add(spell);

        public void Cast(int index)
        {
            if (index < 0 || index >= _spells.Count)
                return;

            _spells[index].TryCast();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            for (int i = 0; i < _spells.Count; i++)
                _spells[i].Tick(deltaTime);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _spells.Count; i++)
                _spells[i].Dispose();
        }
    }
}