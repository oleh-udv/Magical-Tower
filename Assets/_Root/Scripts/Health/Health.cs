namespace _Root.Scripts.Health
{
    using System;
    using UnityEngine;

    public sealed class Health
    {
        public event Action OnDied;
        public event Action<float, float> OnChanged;

        public float Max { get; }
        public float Current { get; private set; }
        public bool IsAlive => Current > 0f;

        public Health(float max)
        {
            Max = max;
            Current = max;
        }

        public void Reduce(float amount)
        {
            if (!IsAlive)
                return;

            Current = Mathf.Max(0f, Current - amount);
            OnChanged?.Invoke(Current, Max);

            if (Current <= 0f)
                OnDied?.Invoke();
        }
    }
}