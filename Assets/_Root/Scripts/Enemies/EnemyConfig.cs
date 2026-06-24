namespace _Root.Scripts.Enemies
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Configs/Enemy", fileName = "EnemyConfig")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [SerializeField] private Enemy prefab;
        [SerializeField] private float health = 10f;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float damage = 5f;
        [SerializeField] private float attackInterval = 1f;
        [SerializeField] private float scale = 1f;

        public Enemy Prefab => prefab;
        public float Health => health;
        public float MoveSpeed => moveSpeed;
        public float Damage => damage;
        public float AttackInterval => attackInterval;
        public float Scale => scale;
    }
}