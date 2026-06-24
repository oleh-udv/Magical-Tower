namespace _Root.Scripts.Core
{
    using Damage;
    using Difficulty;
    using Effects;
    using Effects.Burning;
    using Enemies.Registries;
    using Enemies.Spawn;
    using Spells;
    using Tower;
    using UnityEngine;

    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Configs")] 
        [SerializeField] private TowerConfig towerConfig;
        [SerializeField] private DifficultyConfig difficultyConfig;
        [SerializeField] private SpellConfig[] spellConfigs;

        [Header("Scene refs")] 
        [SerializeField] private Camera gameCamera;

        [SerializeField] private Tower tower;
        [SerializeField] private Transform castOrigin;
        [SerializeField] private Transform enemiesParent;
        [SerializeField] private Transform projectilesParent;
        [SerializeField] private EffectRunner effectRunner;
        [SerializeField] private SpellHud spellHud;
        [SerializeField] private SpellCaster spellCaster;
        [SerializeField] private float groundY;

        [Header("UI")] 
        [SerializeField] private DamageNumberSpawner damageNumberSpawner;
        [SerializeField] private TowerHealthView towerHealthView;
        [SerializeField] private GameObject gameOverPanel;

        private EnemySpawner _enemySpawner;
        private GameOverHandler _gameOverHandler;

        private void Start()
        {
            damageNumberSpawner.Initialize(gameCamera);
            tower.Initialize(towerConfig, damageNumberSpawner);
            towerHealthView.Bind(tower);

            var enemyRegistry = new EnemyRegistry();
            var enemyFactory = new EnemyFactory(tower, enemyRegistry, damageNumberSpawner, enemiesParent);
            var projectileFactory = new ProjectileFactory(projectilesParent);
            var burningEffectFactory = new BurningEffectFactory(effectRunner);

            var spellDeps = new SpellDependencies(enemyRegistry, gameCamera, castOrigin,
                projectileFactory, damageNumberSpawner, burningEffectFactory, groundY);

            foreach (var t in spellConfigs)
                spellCaster.AddSpell(t.CreateSpell(spellDeps));

            spellHud.Build(spellCaster);

            _enemySpawner = new EnemySpawner(difficultyConfig, enemyFactory, tower.Transform, this);
            _gameOverHandler = new GameOverHandler(tower, _enemySpawner, enemyRegistry, gameOverPanel);
            _enemySpawner.Start();
        }
    }
}
