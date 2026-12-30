using System.Collections.Generic;
using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Architecture.Ports.Round;

namespace SheepYeet.Tests.EditMode
{
    public sealed class RecordRoundResultOperationTest
    {
        private sealed class FakeRoundRecordRepository : IRoundRecordRepository
        {
            private readonly Dictionary<string, RoundRecordData> storage = new Dictionary<string, RoundRecordData>();

            public RoundRecordData Load(string boardKey)
                => storage.TryGetValue(boardKey, out RoundRecordData data) ? data : null;

            public void Save(RoundRecordData data) => storage[data.BoardKey] = data;
        }

        [Test]
        public void RecordSoloOrCoop_TracksNewRecordAndSortsTopFive()
        {
            var repo = new FakeRoundRecordRepository();
            var op = new RecordRoundResultOperation(repo, maxTopEntries: 5);

            RoundRecordSummary first = op.RecordSoloOrCoop("RanchArena_Single", 300);
            Assert.IsTrue(first.IsNewRecord);
            Assert.AreEqual(300, first.BestScore);

            RoundRecordSummary lower = op.RecordSoloOrCoop("RanchArena_Single", 150);
            Assert.IsFalse(lower.IsNewRecord);
            Assert.AreEqual(300, lower.BestScore);

            RoundRecordSummary higher = op.RecordSoloOrCoop("RanchArena_Single", 650);
            Assert.IsTrue(higher.IsNewRecord);
            Assert.AreEqual(650, higher.BestScore);

            op.RecordSoloOrCoop("RanchArena_Single", 400);
            op.RecordSoloOrCoop("RanchArena_Single", 500);
            RoundRecordSummary trimmed = op.RecordSoloOrCoop("RanchArena_Single", 200);

            Assert.AreEqual(5, trimmed.TopScores.Count);
            Assert.AreEqual(650, trimmed.TopScores[0]);
            Assert.AreEqual(200, trimmed.TopScores[4]);
        }

        [Test]
        public void RecordVersus_IncrementsSeriesWinsAndIgnoresDraw()
        {
            var repo = new FakeRoundRecordRepository();
            var op = new RecordRoundResultOperation(repo);

            RoundRecordSummary r1 = op.RecordVersus("RanchArena_Versus", 500, 300, VersusResult.Player1Wins);
            Assert.AreEqual(1, r1.VersusP1Wins);
            Assert.AreEqual(0, r1.VersusP2Wins);

            RoundRecordSummary r2 = op.RecordVersus("RanchArena_Versus", 200, 450, VersusResult.Player2Wins);
            Assert.AreEqual(1, r2.VersusP1Wins);
            Assert.AreEqual(1, r2.VersusP2Wins);

            RoundRecordSummary draw = op.RecordVersus("RanchArena_Versus", 300, 300, VersusResult.Draw);
            Assert.AreEqual(1, draw.VersusP1Wins);
            Assert.AreEqual(1, draw.VersusP2Wins);
        }
    }
}
