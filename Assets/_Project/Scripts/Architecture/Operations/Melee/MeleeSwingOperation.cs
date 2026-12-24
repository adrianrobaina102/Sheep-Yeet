using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Operations.Melee
{
    public sealed class MeleeSwingOperation
    {
        private readonly WeaponData data;
        private float cooldownRemaining;
        private int remainingHits;

        public WeaponData Data => data;
        public int RemainingHits => remainingHits;
        public float CooldownRemaining => cooldownRemaining;
        public bool IsInfiniteDurability => data.MaxDurability == 0;
        public bool IsBroken => !IsInfiniteDurability && remainingHits <= 0;
        public bool CanSwing => !IsBroken && cooldownRemaining <= 0f;

        public MeleeSwingOperation(WeaponData data)
        {
            this.data = data;
            cooldownRemaining = 0f;
            remainingHits = data.MaxDurability;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || cooldownRemaining <= 0f)
                return;

            cooldownRemaining -= deltaTime;
            if (cooldownRemaining < 0f)
                cooldownRemaining = 0f;
        }

        public bool TryConsumeSwing()
        {
            if (!CanSwing)
                return false;

            cooldownRemaining = data.Cooldown;
            if (!IsInfiniteDurability)
                remainingHits--;

            return true;
        }
    }
}
