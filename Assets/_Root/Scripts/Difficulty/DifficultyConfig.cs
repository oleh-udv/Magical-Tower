namespace _Root.Scripts.Difficulty
{
    using System;
    using Enemies;
    using UnityEngine;
    using Random = UnityEngine.Random;

    [CreateAssetMenu(menuName = "Configs/Difficulty", fileName = "DifficultyConfig")]
    public sealed class DifficultyConfig : ScriptableObject
    {
        [SerializeField] private AnimationCurve spawnRatePerSecond;
        [SerializeField] private float curveModifier = 10f;
        [SerializeField] private float curveDuration = 300f;

        [SerializeField] private EnemyWeightConfig[] enemyWeights;
        [SerializeField] private float spawnRadius = 18f;

        public float SpawnRadius => spawnRadius;

        public float GetSpawnsPerSecond(float elapsedTime)
        {
            var time = Mathf.Min(elapsedTime, curveDuration);
            return Mathf.Max(0.01f, spawnRatePerSecond.Evaluate(time) * curveModifier);
        }

        public EnemyConfig GetWeightedRandomEnemy()
        {
            var totalWeight = 0f;

            for (int i = 0; i < enemyWeights.Length; i++)
                totalWeight += enemyWeights[i].Weight;

            var roll = Random.Range(0f, totalWeight);

            for (int i = 0; i < enemyWeights.Length; i++)
            {
                roll -= enemyWeights[i].Weight;
                if (roll <= 0f)
                    return enemyWeights[i].EnemyConfig;
            }

            return enemyWeights[0].EnemyConfig;
        }

        [Serializable]
        public struct EnemyWeightConfig
        {
            public EnemyConfig EnemyConfig;
            public float Weight;
        }
    }
}