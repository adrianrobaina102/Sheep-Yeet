namespace SheepYeet.Architecture.Model
{
    public readonly struct WeaponData
    {
        public readonly float Force;
        public readonly float UpwardForce;
        public readonly float Range;
        public readonly float HitRadius;
        public readonly float Cooldown;
        public readonly int MaxDurability;

        public WeaponData(
            float force,
            float upwardForce,
            float range,
            float hitRadius,
            float cooldown,
            int maxDurability)
        {
            Force = force < 0f ? 0f : force;
            UpwardForce = upwardForce < 0f ? 0f : upwardForce;
            Range = range < 0.1f ? 0.1f : range;
            HitRadius = hitRadius < 0.1f ? 0.1f : hitRadius;
            Cooldown = cooldown < 0f ? 0f : cooldown;
            MaxDurability = maxDurability < 0 ? 0 : maxDurability;
        }
    }
}
