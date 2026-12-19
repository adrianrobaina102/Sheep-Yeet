using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct UserSettings : IEquatable<UserSettings>
    {
        public const string DefaultGrabKey = "E";
        public const string DefaultDropThrowKey = "Q";

        public float Sensitivity { get; }
        public bool InvertY { get; }
        public string GrabKey { get; }
        public string DropThrowKey { get; }

        public UserSettings(
            float sensitivity,
            bool invertY,
            string grabKey = DefaultGrabKey,
            string dropThrowKey = DefaultDropThrowKey)
        {
            Sensitivity = sensitivity;
            InvertY = invertY;
            GrabKey = string.IsNullOrWhiteSpace(grabKey) ? DefaultGrabKey : grabKey;
            DropThrowKey = string.IsNullOrWhiteSpace(dropThrowKey) ? DefaultDropThrowKey : dropThrowKey;
        }

        public bool Equals(UserSettings other)
            => Sensitivity.Equals(other.Sensitivity)
               && InvertY == other.InvertY
               && string.Equals(GrabKey, other.GrabKey, StringComparison.OrdinalIgnoreCase)
               && string.Equals(DropThrowKey, other.DropThrowKey, StringComparison.OrdinalIgnoreCase);

        public override bool Equals(object obj) => obj is UserSettings other && Equals(other);

        public override int GetHashCode()
            => HashCode.Combine(Sensitivity, InvertY, GrabKey?.ToUpperInvariant(), DropThrowKey?.ToUpperInvariant());
    }
}
