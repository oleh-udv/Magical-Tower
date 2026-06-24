namespace _Root.Scripts.Core
{
    using Enemies.Spawn;
    using Tower;
    using UnityEngine;

    public class GameOverHandler
    {
        private readonly Tower _tower;
        private readonly EnemySpawner _spawner;
        private readonly GameObject _gameOverPanel;

        public GameOverHandler(Tower tower, EnemySpawner spawner, GameObject gameOverPanel)
        {
            _tower = tower;
            _spawner = spawner;
            _gameOverPanel = gameOverPanel;
            _tower.OnDestroyed += OnTowerOnDestroyed;
        }

        private void OnTowerOnDestroyed()
        {
            _spawner.Stop();

            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(true);

            _tower.OnDestroyed -= OnTowerOnDestroyed;
        }
    }
}