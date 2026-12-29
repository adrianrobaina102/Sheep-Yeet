using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Ports.Events;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events
{
    public abstract class GameEventBehaviour : MonoBehaviour, IGameEventEffect
    {
        [SerializeField] private string eventId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea(1, 2)] private string ironicMessage;
        [SerializeField, Min(0f)] private float durationSeconds = 10f;
        [SerializeField] private bool isPositive = true;

        public RandomEventDefinition Definition =>
            new RandomEventDefinition(
                string.IsNullOrEmpty(eventId) ? GetType().Name : eventId,
                displayName,
                durationSeconds,
                isPositive,
                ironicMessage);

        public abstract void OnStart();
        public abstract void OnEnd();
    }
}
