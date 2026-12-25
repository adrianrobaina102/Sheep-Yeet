using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Melee;

namespace SheepYeet.Tests.EditMode
{
    public sealed class MeleeSwingOperationTest
    {
        private static WeaponData CreateSampleWeapon(int durability = 3)
            => new WeaponData(8f, 20f, 1.5f, 5f, 2.2f, 0.9f, 0.5f, durability);

        [Test]
        public void TryConsumeSwing_StartsCooldownWithoutConsumingDurability()
        {
            MeleeSwingOperation op = new MeleeSwingOperation(CreateSampleWeapon(3));

            bool swung = op.TryConsumeSwing();

            Assert.IsTrue(swung);
            Assert.IsFalse(op.CanSwing);
            Assert.AreEqual(3, op.RemainingHits);
            Assert.AreEqual(0.5f, op.CooldownRemaining, 0.001f);
            Assert.IsFalse(op.IsBroken);
        }

        [Test]
        public void ConsumeHit_DecrementsDurabilityAndBreaksAtZero()
        {
            MeleeSwingOperation op = new MeleeSwingOperation(CreateSampleWeapon(2));

            op.ConsumeHit();
            Assert.AreEqual(1, op.RemainingHits);
            Assert.IsFalse(op.IsBroken);

            op.ConsumeHit();
            Assert.AreEqual(0, op.RemainingHits);
            Assert.IsTrue(op.IsBroken);
            Assert.IsFalse(op.CanSwing);
        }

        [Test]
        public void Tick_RestoresSwingAfterCooldownExpires()
        {
            MeleeSwingOperation op = new MeleeSwingOperation(CreateSampleWeapon(3));
            op.TryConsumeSwing();

            op.Tick(0.5f);

            Assert.IsTrue(op.CanSwing);
            Assert.AreEqual(0f, op.CooldownRemaining, 0.001f);
            Assert.IsTrue(op.TryConsumeSwing());
        }

        [Test]
        public void InfiniteOverride_NeverBreaksEvenWithFiniteDurability()
        {
            MeleeSwingOperation op = new MeleeSwingOperation(CreateSampleWeapon(1), infiniteOverride: true);

            for (int i = 0; i < 5; i++)
            {
                Assert.IsTrue(op.TryConsumeSwing());
                op.ConsumeHit();
                op.Tick(0.5f);
            }

            Assert.IsTrue(op.IsInfiniteDurability);
            Assert.IsFalse(op.IsBroken);
            Assert.IsTrue(op.CanSwing);
        }

        [Test]
        public void CalculateForce_InterpolatesAndClampsBetweenMinAndMax()
        {
            MeleeSwingOperation op = new MeleeSwingOperation(CreateSampleWeapon());

            Assert.AreEqual(8f, op.CalculateForce(-0.5f), 0.001f);
            Assert.AreEqual(14f, op.CalculateForce(0.5f), 0.001f);
            Assert.AreEqual(20f, op.CalculateForce(1.5f), 0.001f);
        }
    }
}
