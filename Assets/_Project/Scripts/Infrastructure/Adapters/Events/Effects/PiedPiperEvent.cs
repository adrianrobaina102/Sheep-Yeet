using SheepYeet.Infrastructure.Adapters.Sheep;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class PiedPiperEvent : GameEventBehaviour
    {
        public override void OnStart() => SheepMovement.IsGlobalPiedPiperActive = true;

        public override void OnEnd() => SheepMovement.IsGlobalPiedPiperActive = false;

        private void OnDisable() => SheepMovement.IsGlobalPiedPiperActive = false;
    }
}
