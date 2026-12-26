using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_RoundConfig", menuName = "Sheep Yeet/Config/Round Config")]
    public sealed class SO_RoundConfig : ScriptableObject
    {
        [SerializeField] private GameMode mode = GameMode.Developer;
        [SerializeField] private MatchMode matchMode = MatchMode.SinglePlayer;
        [SerializeField, Min(5f)] private float roundDurationSeconds = 120f;
        [SerializeField, Min(1f)] private float devTimeStepSeconds = 10f;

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
        public float RoundDurationSeconds => roundDurationSeconds;
        public float DevTimeStepSeconds => devTimeStepSeconds;
    }
}
