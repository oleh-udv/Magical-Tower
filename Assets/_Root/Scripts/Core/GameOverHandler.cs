namespace _Root.Scripts.Core
{
    using Enemies.Registries;
    using Enemies.Spawn;
    using Tower;
    using UnityEngine;

    public class GameOverHandler
    {
        private readonly Tower _tower;
        private readonly EnemySpawner _spawner;
        private readonly GameObject _gameOverPanel;
        private readonly IEnemyRegistry _enemyRegistry;

        public GameOverHandler(Tower tower, EnemySpawner spawner, IEnemyRegistry enemyRegistry, GameObject gameOverPanel)
        {
            _tower = tower;
            _spawner = spawner;
            _gameOverPanel = gameOverPanel;
            _enemyRegistry = enemyRegistry;
            
            _tower.OnDestroyed += OnTowerOnDestroyed;
        }

        private void OnTowerOnDestroyed()
        {
            _spawner.Stop();
            _enemyRegistry.DeactivateAll();

            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(true);

            _tower.OnDestroyed -= OnTowerOnDestroyed;
        }
    }
}