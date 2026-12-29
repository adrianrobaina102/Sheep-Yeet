using SheepYeet.Infrastructure.Adapters.Sheep;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class GeneralNapEvent : GameEventBehaviour
    {
        public override void OnStart() => SheepMovement.IsGlobalNapActive = true;

        public override void OnEnd() => SheepMovement.IsGlobalNapActive = false;

        private void OnDisable() => SheepMovement.IsGlobalNapActive = false;
    }
}
