namespace _Root.Scripts.Damage
{
    using UnityEngine;

    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(float amount, Vector3 hitPoint);
    }
}