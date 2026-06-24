namespace _Root.Scripts.Damage
{
    using Core.Pools;
    using UnityEngine;

    public sealed class DamageNumberSpawner : MonoBehaviour, IDamageNumberSpawner
    {
        [SerializeField] private DamageNumber prefab;
        [SerializeField] private RectTransform container;
        [SerializeField] private int startElementsCount = 20;

        private Camera _camera;
        private ObjectPool<DamageNumber> _pool;

        public void Initialize(Camera camera)
        {
            _camera = camera;
            _pool = new ObjectPool<DamageNumber>(prefab, container, startElementsCount);
        }

        public void Spawn(float amount, Vector3 worldPosition, bool isTowerDamage)
        {
            DamageNumber number = _pool.Get(false);
            number.Initialize(_camera, n => _pool.Release(n));
            number.Show(amount, worldPosition, isTowerDamage);
        }
    }
}