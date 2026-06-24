namespace _Root.Scripts.Spells
{
    using UnityEngine;
    using UnityEngine.UI;

    public sealed class SpellButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image iconImage;
        [SerializeField] private Image cooldownOverlay;

        private ISpell _spell;

        public void Bind(ISpell spell)
        {
            _spell = spell;
            iconImage.sprite = spell.Config.Icon;
            button.onClick.AddListener(OnClicked);
        }

        private void OnClicked() => _spell?.TryCast();

        private void Update()
        {
            if (_spell == null)
                return;

            float ready = _spell.CooldownNormalized;
            cooldownOverlay.fillAmount = 1f - ready;
            button.interactable = _spell.IsReady;
        }

        private void OnDestroy() => button.onClick.RemoveListener(OnClicked);
    }
}