using System;
using System.Collections.Generic;

namespace SheepYeet.Architecture.Model
{
    public sealed class RoundRecordData
    {
        public string BoardKey { get; }
        public IReadOnlyList<int> TopScores { get; }
        public int VersusP1Wins { get; }
        public int VersusP2Wins { get; }

        public RoundRecordData(string boardKey, IReadOnlyList<int> topScores, int versusP1Wins = 0, int versusP2Wins = 0)
        {
            BoardKey = boardKey ?? string.Empty;
            TopScores = topScores ?? Array.Empty<int>();
            VersusP1Wins = Math.Max(0, versusP1Wins);
            VersusP2Wins = Math.Max(0, versusP2Wins);
        }
    }

    public readonly struct RoundRecordSummary
    {
        public int BestScore { get; }
        public bool IsNewRecord { get; }
        public IReadOnlyList<int> TopScores { get; }
        public int VersusP1Wins { get; }
        public int VersusP2Wins { get; }

        public RoundRecordSummary(
            int bestScore,
            bool isNewRecord,
            IReadOnlyList<int> topScores,
            int versusP1Wins,
            int versusP2Wins)
        {
            BestScore = bestScore;
            IsNewRecord = isNewRecord;
            TopScores = topScores ?? Array.Empty<int>();
            VersusP1Wins = Math.Max(0, versusP1Wins);
            VersusP2Wins = Math.Max(0, versusP2Wins);
        }
    }
}
