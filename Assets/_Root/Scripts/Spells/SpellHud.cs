namespace _Root.Scripts.Spells
{
    using UnityEngine;

    public class SpellHud : MonoBehaviour
    {
        [SerializeField] private SpellButton buttonPrefab;
        [SerializeField] private RectTransform container;

        public void Build(SpellCaster caster)
        {
            foreach (ISpell spell in caster.Spells)
            {
                SpellButton button = Instantiate(buttonPrefab, container);
                button.Bind(spell);
            }
        }
    }
}