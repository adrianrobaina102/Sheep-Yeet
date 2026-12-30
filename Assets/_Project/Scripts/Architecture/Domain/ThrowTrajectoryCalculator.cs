using System;
using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Domain
{
    public static class ThrowTrajectoryCalculator
    {
        private const float MinMass = 0.01f;
        private const float MinStepSeconds = 0.005f;

        public static TrajectoryPoint ComputeInitialVelocity(
            TrajectoryPoint forward,
            float forwardForce,
            float upwardForce,
            float mass)
        {
            float safeMass = Math.Max(MinMass, mass);
            return new TrajectoryPoint(
                (forward.X * forwardForce) / safeMass,
                (forward.Y * forwardForce + upwardForce) / safeMass,
                (forward.Z * forwardForce) / safeMass);
        }

        public static TrajectoryPoint[] SamplePoints(
            TrajectoryPoint origin,
            TrajectoryPoint initialVelocity,
            float gravityY,
            float extraUpwardAcceleration,
            float maxRiseSpeed,
            float floatDurationSeconds,
            float stepSeconds,
            int maxPoints)
        {
            if (maxPoints <= 0)
                return Array.Empty<TrajectoryPoint>();

            float dt = Math.Max(MinStepSeconds, stepSeconds);
            TrajectoryPoint[] points = new TrajectoryPoint[maxPoints];

            float x = origin.X;
            float y = origin.Y;
            float z = origin.Z;
            float vx = initialVelocity.X;
            float vy = initialVelocity.Y;
            float vz = initialVelocity.Z;
            float elapsed = 0f;

            points[0] = origin;
            for (int i = 1; i < maxPoints; i++)
            {
                float accelY = gravityY;
                if (extraUpwardAcceleration > 0f && elapsed < floatDurationSeconds && vy < maxRiseSpeed)
                    accelY += extraUpwardAcceleration;

                vy += accelY * dt;
                if (extraUpwardAcceleration > 0f && elapsed < floatDurationSeconds && vy > maxRiseSpeed)
                    vy = maxRiseSpeed;

                x += vx * dt;
                y += vy * dt;
                z += vz * dt;
                elapsed += dt;

                points[i] = new TrajectoryPoint(x, y, z);
            }

            return points;
        }
    }
}
