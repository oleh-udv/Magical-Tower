namespace _Root.Scripts.Spells
{
    using Core.Pools;
    using UnityEngine;

    public abstract class ProjectileBase : MonoBehaviour, IPoolable
    {
        protected float Damage;
        protected float Speed;

        protected System.Action<ProjectileBase> OnReleased;

        public void Configure(float damage, float speed, System.Action<ProjectileBase> onReleased)
        {
            Damage = damage;
            Speed = speed;
            OnReleased = onReleased;
        }

        protected void Release() => OnReleased?.Invoke(this);

        public virtual void OnSpawned()
        {
        }

        public virtual void OnDespawned()
        {
        }
    }
}