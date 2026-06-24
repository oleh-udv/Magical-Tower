namespace _Root.Scripts.Effects
{
    public interface IEffect
    {
        bool IsFinished { get; }
        void Tick(float deltaTime);
    }
}