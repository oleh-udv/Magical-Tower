namespace _Root.Scripts.Tower
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Configs/Tower", fileName = "TowerConfig")]
    public sealed class TowerConfig : ScriptableObject
    {
        [SerializeField] private float maxHealth = 100f;

        public float MaxHealth => maxHealth;
    }
}