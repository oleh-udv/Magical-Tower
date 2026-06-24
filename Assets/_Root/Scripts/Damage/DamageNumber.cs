namespace _Root.Scripts.Damage
{
    using Core.Pools;
    using TMPro;
    using UnityEngine;

    public sealed class DamageNumber : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private float lifetime = 1f;
        [SerializeField] private float riseSpeed = 1.5f;
        [SerializeField] private Color enemyColor = Color.white;
        [SerializeField] private Color towerColor = Color.red;

        private Camera _camera;
        private Vector3 _worldPosition;
        private float _elapsed;
        private System.Action<DamageNumber> onReleased;
        private bool _active;

        public void Initialize(Camera camera, System.Action<DamageNumber> released)
        {
            _camera = camera;
            onReleased = released;
        }

        public void Show(float amount, Vector3 worldPosition, bool isTowerDamage)
        {
            _worldPosition = worldPosition;
            transform.position = _camera.WorldToScreenPoint(_worldPosition);
            _elapsed = 0f;
            _active = true;
            label.text = Mathf.RoundToInt(amount).ToString();
            label.color = isTowerDamage ? towerColor : enemyColor;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (!_active)
                return;

            _elapsed += Time.deltaTime;
            _worldPosition += Vector3.up * (riseSpeed * Time.deltaTime);
            transform.position = _camera.WorldToScreenPoint(_worldPosition);

            if (_elapsed >= lifetime)
            {
                _active = false;
                onReleased?.Invoke(this);
            }
        }

        public void OnSpawned()
        {
        }

        public void OnDespawned() => _active = false;
    }
}