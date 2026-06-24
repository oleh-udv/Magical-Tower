namespace _Root.Scripts.Tower
{
    using UnityEngine;
    using UnityEngine.UI;

    public sealed class TowerHealthView : MonoBehaviour
    {
        [SerializeField] private Image fill;

        private Tower _tower;

        public void Bind(Tower tower)
        {
            _tower = tower;
            _tower.OnHealthChanged += OnHealthChanged;
        }

        private void OnHealthChanged(float current, float max)
        {
            fill.fillAmount = max > 0f ? current / max : 0f;
        }

        private void OnDestroy()
        {
            if (_tower != null) _tower.OnHealthChanged -= OnHealthChanged;
        }
    }
}