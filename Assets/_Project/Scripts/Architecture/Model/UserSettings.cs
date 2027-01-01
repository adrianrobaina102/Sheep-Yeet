using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct UserSettings : IEquatable<UserSettings>
    {
        public const string DefaultGrabKey = "E";
        public const string DefaultDropThrowKey = "Q";
        public const string DefaultAttackKey = "Mouse0";
        public const float DefaultMasterVolume = 1f;

        public float Sensitivity { get; }
        public bool InvertY { get; }
        public string GrabKey { get; }
        public string DropThrowKey { get; }
        public string AttackKey { get; }
        public bool MinimalHud { get; }
        public float MasterVolume { get; }

        public UserSettings(
            float sensitivity,
            bool invertY,
            string grabKey = DefaultGrabKey,
            string dropThrowKey = DefaultDropThrowKey,
            string attackKey = DefaultAttackKey,
            bool minimalHud = false,
            float masterVolume = DefaultMasterVolume)
        {
            Sensitivity = sensitivity;
            InvertY = invertY;
            GrabKey = string.IsNullOrWhiteSpace(grabKey) ? DefaultGrabKey : grabKey;
            DropThrowKey = string.IsNullOrWhiteSpace(dropThrowKey) ? DefaultDropThrowKey : dropThrowKey;
            AttackKey = string.IsNullOrWhiteSpace(attackKey) ? DefaultAttackKey : attackKey;
            MinimalHud = minimalHud;
            MasterVolume = Math.Clamp(masterVolume, 0f, 1f);
        }

        public bool Equals(UserSettings other)
            => Sensitivity.Equals(other.Sensitivity)
               && InvertY == other.InvertY
               && MinimalHud == other.MinimalHud
               && MasterVolume.Equals(other.MasterVolume)
               && string.Equals(GrabKey, other.GrabKey, StringComparison.OrdinalIgnoreCase)
               && string.Equals(DropThrowKey, other.DropThrowKey, StringComparison.OrdinalIgnoreCase)
               && string.Equals(AttackKey, other.AttackKey, StringComparison.OrdinalIgnoreCase);

        public override bool Equals(object obj) => obj is UserSettings other && Equals(other);

        public override int GetHashCode()
            => HashCode.Combine(
                Sensitivity,
                InvertY,
                MinimalHud,
                MasterVolume,
                GrabKey?.ToUpperInvariant(),
                DropThrowKey?.ToUpperInvariant(),
                AttackKey?.ToUpperInvariant());
    }
}
