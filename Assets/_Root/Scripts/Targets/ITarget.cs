namespace _Root.Scripts.Targets
{
    using UnityEngine;

    public interface ITarget
    {
        Transform Transform { get; }
        bool IsAlive { get; }
    }
}