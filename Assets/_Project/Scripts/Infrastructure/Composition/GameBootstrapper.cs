using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Infrastructure.Adapters.Corral;
using UnityEngine;

namespace SheepYeet.Infrastructure.Composition
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private CorralZone corralZone;
        [SerializeField] private ScoreUI scoreUI;

        private DeliverSheepOperation deliverOperation;

        private void Awake()
        {
            deliverOperation = new DeliverSheepOperation();
            corralZone?.Initialize(deliverOperation);
            scoreUI?.UpdateScore(deliverOperation.CurrentScore);
        }

        private void OnEnable()
        {
            if (deliverOperation != null)
                deliverOperation.OnScoreChanged += HandleScoreChanged;
        }

        private void OnDisable()
        {
            if (deliverOperation != null)
                deliverOperation.OnScoreChanged -= HandleScoreChanged;
        }

        private void HandleScoreChanged(ScoreState state)
        {
            scoreUI?.UpdateScore(state);
        }
    }
}
