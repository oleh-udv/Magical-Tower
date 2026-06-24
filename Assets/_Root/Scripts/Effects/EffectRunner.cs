namespace _Root.Scripts.Effects
{
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class EffectRunner : MonoBehaviour, IEffectRunner
    {
        private readonly List<IEffect> _effects = new();

        public void Add(IEffect effect)
        {
            if (effect != null) _effects.Add(effect);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                IEffect effect = _effects[i];
                effect.Tick(deltaTime);

                if (effect.IsFinished)
                    _effects.RemoveAt(i);
            }
        }
    }
}