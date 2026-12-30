using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Ports.Events
{
    public interface IGameEventEffect
    {
        RandomEventDefinition Definition { get; }
        void OnStart();
        void OnEnd();
    }
}
