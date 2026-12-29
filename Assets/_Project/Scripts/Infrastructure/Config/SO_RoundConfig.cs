using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_RoundConfig", menuName = "Sheep Yeet/Config/Round Config")]
    public sealed class SO_RoundConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Modo de reglas: Normal (partida real), Developer (atajos dev y armas infinitas) o Sandbox (sin reloj ni corral).")] private GameMode mode = GameMode.Developer;
        [SerializeField, Tooltip("Formato de jugadores: SinglePlayer, CoopSplitScreen (2 en 1 corral) o VersusSplitScreen (1v1 en 2 corrales).")] private MatchMode matchMode = MatchMode.SinglePlayer;
        [SerializeField, Tooltip("En Versus 1v1, permite al rival robar o sacar ovejas ya entregadas del corral contrario.")] private bool allowCorralStealing = true;
        [SerializeField, Min(5f), Tooltip("Duración total de la ronda en segundos.")] private float roundDurationSeconds = 120f;
        [SerializeField, Min(1f), Tooltip("Segundos que suma o resta cada pulsación de +/- en modo Developer.")] private float devTimeStepSeconds = 10f;

        public GameMode EffectiveMode
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return mode;
#else
                return mode == GameMode.Developer ? GameMode.Normal : mode;
#endif
            }
        }

        public MatchMode MatchMode => matchMode;
        public bool AllowCorralStealing => allowCorralStealing;
        public float RoundDurationSeconds => roundDurationSeconds;
        public float DevTimeStepSeconds => devTimeStepSeconds;
    }
}
