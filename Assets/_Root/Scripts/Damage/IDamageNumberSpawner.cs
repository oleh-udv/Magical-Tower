namespace _Root.Scripts.Damage
{
    using UnityEngine;

    public interface IDamageNumberSpawner
    {
        void Spawn(float amount, Vector3 worldPosition, bool isTowerDamage);
    }
}