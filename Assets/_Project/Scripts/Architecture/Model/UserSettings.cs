using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct UserSettings : IEquatable<UserSettings>
    {
        public float Sensitivity { get; }
        public bool InvertY { get; }

        public UserSettings(float sensitivity, bool invertY)
        {
            Sensitivity = sensitivity;
            InvertY = invertY;
        }

        public bool Equals(UserSettings other)
            => Sensitivity.Equals(other.Sensitivity) && InvertY == other.InvertY;

        public override bool Equals(object obj) => obj is UserSettings other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Sensitivity, InvertY);
    }
}
