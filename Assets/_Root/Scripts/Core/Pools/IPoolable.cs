namespace _Root.Scripts.Core.Pools
{
    public interface IPoolable
    {
        void OnSpawned();
        void OnDespawned();
    }
}