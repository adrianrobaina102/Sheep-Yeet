using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Operations.Melee
{
    public sealed class MeleeSwingOperation
    {
        private readonly WeaponData data;
        private readonly bool infiniteOverride;
        private float cooldownRemaining;
        private int remainingHits;

        public WeaponData Data => data;
        public int RemainingHits => remainingHits;
        public float CooldownRemaining => cooldownRemaining;
        public bool IsInfiniteDurability => infiniteOverride || data.MaxDurability == 0;
        public bool IsBroken => !IsInfiniteDurability && remainingHits <= 0;
        public bool CanSwing => !IsBroken && cooldownRemaining <= 0f;

        public MeleeSwingOperation(WeaponData data, bool infiniteOverride = false, int? initialRemainingHits = null)
        {
            this.data = data;
            this.infiniteOverride = infiniteOverride;
            cooldownRemaining = 0f;
            remainingHits = initialRemainingHits ?? data.MaxDurability;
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
            return true;
        }

        public void ConsumeHit()
        {
            if (IsInfiniteDurability || remainingHits <= 0)
                return;

            remainingHits--;
        }

        public float CalculateForce(float charge01)
        {
            float clamped = charge01 < 0f ? 0f : (charge01 > 1f ? 1f : charge01);
            return data.MinForce + (data.MaxForce - data.MinForce) * clamped;
        }
    }
}
