using NUnit.Framework;
using SheepYeet.Architecture.Domain;
using SheepYeet.Architecture.Model;

namespace SheepYeet.Tests.EditMode
{
    public sealed class ThrowTrajectoryCalculatorTest
    {
        [Test]
        public void ComputeInitialVelocity_DividesImpulseByMassSafely()
        {
            var forward = new TrajectoryPoint(0f, 0f, 1f);
            TrajectoryPoint velocity = ThrowTrajectoryCalculator.ComputeInitialVelocity(forward, 15f, 3f, 1.5f);

            Assert.AreEqual(0f, velocity.X, 0.001f);
            Assert.AreEqual(2f, velocity.Y, 0.001f);
            Assert.AreEqual(10f, velocity.Z, 0.001f);
        }

        [Test]
        public void SamplePoints_ArcsDownwardUnderStandardGravity()
        {
            var origin = new TrajectoryPoint(0f, 2f, 0f);
            var velocity = new TrajectoryPoint(0f, 3f, 8f);

            TrajectoryPoint[] points = ThrowTrajectoryCalculator.SamplePoints(
                origin, velocity, -9.81f, 0f, float.MaxValue, 0f, 0.1f, 15);

            Assert.AreEqual(15, points.Length);
            Assert.Greater(points[3].Y, origin.Y);
            Assert.Less(points[14].Y, points[3].Y);
            Assert.Greater(points[14].Z, origin.Z);
        }

        [Test]
        public void SamplePoints_GlidesHigherWhenUpwardLiftIsPresent()
        {
            var origin = new TrajectoryPoint(0f, 1.5f, 0f);
            var velocity = new TrajectoryPoint(0f, 1f, 8f);

            TrajectoryPoint[] normal = ThrowTrajectoryCalculator.SamplePoints(
                origin, velocity, -9.81f, 0f, float.MaxValue, 0f, 0.1f, 10);
            TrajectoryPoint[] balloon = ThrowTrajectoryCalculator.SamplePoints(
                origin, velocity, -9.81f, 10.1f, 2.2f, 2.4f, 0.1f, 10);

            Assert.Greater(balloon[9].Y, normal[9].Y);
        }
    }
}
