namespace _Root.Scripts.Enemies.Registries
{
    using System.Collections.Generic;
    using Targets;
    using UnityEngine;

    public interface IEnemyRegistry
    {
        IReadOnlyList<ITarget> ActiveEnemies { get; }
        void Register(ITarget enemy);
        void Unregister(ITarget enemy);
        ITarget GetRandom();
        IEnumerable<ITarget> GetVisible(Camera camera);
    }
}