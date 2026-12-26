namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    public interface ISheepAbility
    {
        void OnGrabbed() { }
        void OnReleased();
        void OnDelivered();
        void OnUndelivered() { }
    }
}
