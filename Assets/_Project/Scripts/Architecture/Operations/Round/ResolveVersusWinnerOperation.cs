using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Operations.Round
{
    public sealed class ResolveVersusWinnerOperation
    {
        public VersusResult Resolve(ScoreState player1Score, ScoreState player2Score)
        {
            if (player1Score.TotalScore > player2Score.TotalScore)
                return VersusResult.Player1Wins;

            if (player2Score.TotalScore > player1Score.TotalScore)
                return VersusResult.Player2Wins;

            if (player1Score.DeliveredCount > player2Score.DeliveredCount)
                return VersusResult.Player1Wins;

            if (player2Score.DeliveredCount > player1Score.DeliveredCount)
                return VersusResult.Player2Wins;

            return VersusResult.Draw;
        }
    }
}
