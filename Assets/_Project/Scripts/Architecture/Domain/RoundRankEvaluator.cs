using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Domain
{
    public static class RoundRankEvaluator
    {
        public static RoundRankResult Evaluate(int totalScore)
        {
            if (totalScore < 0)
                return new RoundRankResult("F", "Agente Infiltrado", "¿Seguro que no trabajas para las cabras?");

            if (totalScore < 400)
                return new RoundRankResult("C", "Aprendiz del Cayado", "Las ovejas te respetan menos que al espantapájaros.");

            if (totalScore < 900)
                return new RoundRankResult("B", "Pastor Decente", "Ni tan mal, aunque la dorada se ríe desde el tejado.");

            if (totalScore < 1400)
                return new RoundRankResult("A", "Terror del Corral", "Ya vuelan ovejas hasta sin sacar el bate.");

            return new RoundRankResult("S", "Pastor Legendario", "La oveja dorada acaba de pedir cambio de granja.");
        }
    }
}
