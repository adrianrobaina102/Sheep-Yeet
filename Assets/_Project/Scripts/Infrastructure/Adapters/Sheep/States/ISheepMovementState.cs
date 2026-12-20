namespace SheepYeet.Infrastructure.Adapters.Sheep.States
{
    public interface ISheepMovementState
    {
        void Enter(SheepMovement context);
        void FixedUpdate(SheepMovement context);
        void Exit(SheepMovement context);
    }
}
