using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;

namespace SheepYeet.Tests.EditMode
{
    public sealed class ResolveVersusWinnerOperationTest
    {
        [Test]
        public void Resolve_ReturnsPlayer1Wins_WhenPlayer1HasHigherScore()
        {
            var op = new ResolveVersusWinnerOperation();

            VersusResult result = op.Resolve(new ScoreState(200, 2), new ScoreState(100, 3));

            Assert.AreEqual(VersusResult.Player1Wins, result);
        }

        [Test]
        public void Resolve_ReturnsPlayer2Wins_WhenPlayer2HasHigherScore()
        {
            var op = new ResolveVersusWinnerOperation();

            VersusResult result = op.Resolve(new ScoreState(50, 1), new ScoreState(150, 1));

            Assert.AreEqual(VersusResult.Player2Wins, result);
        }

        [Test]
        public void Resolve_BreaksScoreTieByDeliveredCount()
        {
            var op = new ResolveVersusWinnerOperation();

            VersusResult result = op.Resolve(new ScoreState(100, 3), new ScoreState(100, 2));

            Assert.AreEqual(VersusResult.Player1Wins, result);
        }

        [Test]
        public void Resolve_ReturnsDraw_WhenScoreAndDeliveredCountMatch()
        {
            var op = new ResolveVersusWinnerOperation();

            VersusResult result = op.Resolve(new ScoreState(100, 2), new ScoreState(100, 2));

            Assert.AreEqual(VersusResult.Draw, result);
        }
    }
}
