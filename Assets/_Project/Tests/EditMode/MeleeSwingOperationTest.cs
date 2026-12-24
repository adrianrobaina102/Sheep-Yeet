using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Melee;

namespace SheepYeet.Tests.EditMode
{
    public sealed class MeleeSwingOperationTest
    {
        [Test]
        public void TryConsumeSwing_StartsCooldownAndDecrementsDurability()
        {
            WeaponData data = new WeaponData(18f, 5f, 2.2f, 0.9f, 0.5f, 3);
            MeleeSwingOperation op = new MeleeSwingOperation(data);

            bool swung = op.TryConsumeSwing();

            Assert.IsTrue(swung);
            Assert.IsFalse(op.CanSwing);
            Assert.AreEqual(2, op.RemainingHits);
            Assert.AreEqual(0.5f, op.CooldownRemaining, 0.001f);
            Assert.IsFalse(op.IsBroken);
        }

        [Test]
        public void TryConsumeSwing_ReturnsFalseWhileOnCooldown()
        {
            WeaponData data = new WeaponData(18f, 5f, 2.2f, 0.9f, 0.5f, 3);
            MeleeSwingOperation op = new MeleeSwingOperation(data);
            op.TryConsumeSwing();

            op.Tick(0.25f);

            Assert.IsFalse(op.CanSwing);
            Assert.IsFalse(op.TryConsumeSwing());
            Assert.AreEqual(2, op.RemainingHits);
        }

        [Test]
        public void Tick_RestoresSwingAfterCooldownExpires()
        {
            WeaponData data = new WeaponData(18f, 5f, 2.2f, 0.9f, 0.5f, 3);
            MeleeSwingOperation op = new MeleeSwingOperation(data);
            op.TryConsumeSwing();

            op.Tick(0.5f);

            Assert.IsTrue(op.CanSwing);
            Assert.AreEqual(0f, op.CooldownRemaining, 0.001f);
            Assert.IsTrue(op.TryConsumeSwing());
            Assert.AreEqual(1, op.RemainingHits);
        }

        [Test]
        public void TryConsumeSwing_BreaksWeaponWhenDurabilityReachesZero()
        {
            WeaponData data = new WeaponData(18f, 5f, 2.2f, 0.9f, 0.4f, 1);
            MeleeSwingOperation op = new MeleeSwingOperation(data);

            Assert.IsTrue(op.TryConsumeSwing());
            op.Tick(1f);

            Assert.IsTrue(op.IsBroken);
            Assert.IsFalse(op.CanSwing);
            Assert.IsFalse(op.TryConsumeSwing());
        }

        [Test]
        public void InfiniteDurabilityWeapon_NeverBreaks()
        {
            WeaponData data = new WeaponData(18f, 5f, 2.2f, 0.9f, 0.2f, 0);
            MeleeSwingOperation op = new MeleeSwingOperation(data);

            for (int i = 0; i < 5; i++)
            {
                Assert.IsTrue(op.TryConsumeSwing());
                op.Tick(0.2f);
            }

            Assert.IsTrue(op.IsInfiniteDurability);
            Assert.IsFalse(op.IsBroken);
            Assert.IsTrue(op.CanSwing);
        }
    }
}
