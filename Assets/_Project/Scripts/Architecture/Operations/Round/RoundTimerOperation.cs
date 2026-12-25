using System;
using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Operations.Round
{
    public sealed class RoundTimerOperation
    {
        public RoundState State { get; private set; }

        public event Action<RoundState> OnTimeChanged;
        public event Action OnRoundEnded;

        public RoundTimerOperation(float initialSeconds)
        {
            float clamped = Math.Max(0f, initialSeconds);
            State = new RoundState(clamped, isPaused: false, isFinished: clamped <= 0f);
        }

        public void Tick(float deltaTime)
        {
            if (State.IsFinished || State.IsPaused || deltaTime <= 0f)
                return;

            float next = Math.Max(0f, State.RemainingSeconds - deltaTime);
            bool finished = next <= 0f;
            State = new RoundState(next, State.IsPaused, finished);
            OnTimeChanged?.Invoke(State);

            if (finished)
                OnRoundEnded?.Invoke();
        }

        public void AddTime(float seconds)
        {
            if (State.IsFinished)
                return;

            float next = Math.Max(0f, State.RemainingSeconds + seconds);
            bool finished = next <= 0f;
            State = new RoundState(next, State.IsPaused, finished);
            OnTimeChanged?.Invoke(State);

            if (finished)
                OnRoundEnded?.Invoke();
        }

        public void TogglePause()
        {
            if (State.IsFinished)
                return;

            State = new RoundState(State.RemainingSeconds, !State.IsPaused, false);
            OnTimeChanged?.Invoke(State);
        }

        public void ForceEnd()
        {
            if (State.IsFinished)
                return;

            State = new RoundState(0f, isPaused: false, isFinished: true);
            OnTimeChanged?.Invoke(State);
            OnRoundEnded?.Invoke();
        }
    }
}
