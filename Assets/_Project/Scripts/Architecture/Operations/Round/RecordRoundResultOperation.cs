using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Ports.Round;

namespace SheepYeet.Architecture.Operations.Round
{
    public sealed class RecordRoundResultOperation
    {
        private readonly IRoundRecordRepository repository;
        private readonly int maxTopEntries;

        public RecordRoundResultOperation(IRoundRecordRepository repository, int maxTopEntries = 5)
        {
            this.repository = repository;
            this.maxTopEntries = Math.Max(1, maxTopEntries);
        }

        public RoundRecordSummary RecordSoloOrCoop(string boardKey, int score)
        {
            RoundRecordData current = LoadSafe(boardKey);
            bool isNewRecord = current.TopScores.Count == 0 || score > current.TopScores[0];
            List<int> updatedTop = InsertTopScore(current.TopScores, score);

            var updated = new RoundRecordData(boardKey, updatedTop, current.VersusP1Wins, current.VersusP2Wins);
            repository?.Save(updated);

            return new RoundRecordSummary(updatedTop[0], isNewRecord, updatedTop, updated.VersusP1Wins, updated.VersusP2Wins);
        }

        public RoundRecordSummary RecordVersus(string boardKey, int p1Score, int p2Score, VersusResult winner)
        {
            RoundRecordData current = LoadSafe(boardKey);
            int p1Wins = current.VersusP1Wins + (winner == VersusResult.Player1Wins ? 1 : 0);
            int p2Wins = current.VersusP2Wins + (winner == VersusResult.Player2Wins ? 1 : 0);

            int bestInMatch = Math.Max(p1Score, p2Score);
            bool isNewRecord = current.TopScores.Count == 0 || bestInMatch > current.TopScores[0];
            List<int> updatedTop = InsertTopScore(current.TopScores, bestInMatch);

            var updated = new RoundRecordData(boardKey, updatedTop, p1Wins, p2Wins);
            repository?.Save(updated);

            return new RoundRecordSummary(updatedTop[0], isNewRecord, updatedTop, p1Wins, p2Wins);
        }

        private RoundRecordData LoadSafe(string boardKey)
        {
            RoundRecordData loaded = repository?.Load(boardKey);
            return loaded ?? new RoundRecordData(boardKey, Array.Empty<int>());
        }

        private List<int> InsertTopScore(IReadOnlyList<int> existing, int score)
        {
            var list = new List<int>(existing.Count + 1);
            for (int i = 0; i < existing.Count; i++)
                list.Add(existing[i]);

            list.Add(score);
            list.Sort((a, b) => b.CompareTo(a));

            if (list.Count > maxTopEntries)
                list.RemoveRange(maxTopEntries, list.Count - maxTopEntries);

            return list;
        }
    }
}
