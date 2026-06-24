namespace _Root.Scripts.Enemies.Spawn
{
    using System.Collections;
    using Difficulty;
    using UnityEngine;

    public sealed class EnemySpawner
    {
        private readonly DifficultyConfig _config;
        private readonly EnemyFactory _factory;
        private readonly Transform _towerTransform;
        private readonly MonoBehaviour _coroutineHost;

        private Coroutine _routine;
        private float _elapsed;
        private bool _isActive;

        public EnemySpawner(DifficultyConfig config, EnemyFactory factory,
            Transform towerTransform, MonoBehaviour coroutineHost)
        {
            _config = config;
            _factory = factory;
            _towerTransform = towerTransform;
            _coroutineHost = coroutineHost;
        }

        public void Start() => _routine = _coroutineHost.StartCoroutine(SpawnLoop());

        public void Stop()
        {
            if (_routine != null)
                _coroutineHost.StopCoroutine(_routine);

            _routine = null;
            _isActive = false;
        }

        private IEnumerator SpawnLoop()
        {
            _isActive = true;

            while (_isActive)
            {
                float delay = 1f / _config.GetSpawnsPerSecond(_elapsed);
                SpawnOne();
                yield return new WaitForSeconds(delay);
                _elapsed += delay;
            }
        }

        private void SpawnOne()
        {
            EnemyConfig enemyConfig = _config.GetWeightedRandomEnemy();

            if (enemyConfig == null)
                return;

            _factory.Create(enemyConfig, GetSpawnPosition());
        }

        private Vector3 GetSpawnPosition()
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * _config.SpawnRadius;
            return _towerTransform.position + offset;
        }
    }
}