using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Adapters.Sheep.States;
using SheepYeet.Infrastructure.Common;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SheepMovement : MonoBehaviour
    {
        public const string WalkAnimation = "walk_forward";
        public const string RunAnimation = "run_forward";
        public const string IdleAnimation = "idle";
        private const float FleeExitMultiplier = 1.8f;

        [SerializeField] private SO_SheepConfig config;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform groundCheck;
        [SerializeField, Min(0.05f)] private float groundCheckRadius = 0.25f;

        private readonly Collider[] playerHits = new Collider[4];
        private readonly SheepStunnedState stunnedState = new SheepStunnedState();
        private Dictionary<SheepState, ISheepMovementState> states;
        private ISheepMovementState activeState;
        private string currentAnimation;
        private Vector3 panicOrigin;
        private float panicTimer;
        private float knockbackTimer;

        public SO_SheepConfig Config => config;
        public Rigidbody Body { get; private set; }
        public SheepObject SheepObject { get; private set; }
        public SheepState CurrentState { get; private set; }
        public bool IsDelivered => SheepObject != null && SheepObject.Model.IsDelivered;
        public bool IsAbilityControllingMovement { get; set; }

        private void Awake()
        {
            InitializeComponents();
            InitializeStates();
            ChangeState(SheepState.Idle);
        }

        private void FixedUpdate()
        {
            if (knockbackTimer > 0f)
                knockbackTimer -= Time.fixedDeltaTime;

            if (config == null || activeState == null)
                return;

            if (IsAbilityControllingMovement)
            {
                TryTransitionCommonGroundBreaks();
                return;
            }

            activeState.FixedUpdate(this);
        }

        public void ChangeState(SheepState nextState)
        {
            if (states == null || !states.TryGetValue(nextState, out ISheepMovementState next))
                return;

            activeState?.Exit(this);
            CurrentState = nextState;
            activeState = next;
            activeState.Enter(this);
        }

        public void Stun(float duration)
        {
            stunnedState.SetDuration(duration);
            ChangeState(SheepState.Stunned);
        }

        public void PanicAwayFrom(Vector3 origin, float duration)
        {
            if (IsDelivered || CurrentState == SheepState.Held || CurrentState == SheepState.Airborne)
                return;

            panicOrigin = origin;
            panicTimer = Mathf.Max(panicTimer, duration);
            if (CurrentState != SheepState.Flee)
                ChangeState(SheepState.Flee);
        }

        public bool TryTransitionCommonGroundBreaks()
        {
            if (!Body.useGravity)
            {
                ChangeState(SheepState.Held);
                return true;
            }

            if (!IsGrounded())
            {
                ChangeState(SheepState.Airborne);
                return true;
            }

            if (IsDelivered)
            {
                ChangeState(SheepState.Delivered);
                return true;
            }

            return false;
        }

        public bool IsGrounded()
        {
            return config != null &&
                   GroundChecker.IsGrounded(groundCheck, transform, groundCheckRadius, config.GroundLayer);
        }

        public bool IsUpright()
        {
            return Vector3.Angle(transform.up, Vector3.up) < 45f;
        }

        public bool TryGetFleeDirection(bool useExitMultiplier, out Vector3 direction)
        {
            if (panicTimer > 0f)
            {
                panicTimer -= Time.fixedDeltaTime;
                Vector3 awayFromPanic = transform.position - panicOrigin;
                awayFromPanic.y = 0f;
                direction = awayFromPanic.sqrMagnitude > 0.001f ? awayFromPanic.normalized : transform.forward;
                return true;
            }

            float radius = useExitMultiplier ? config.FleeRadius * FleeExitMultiplier : config.FleeRadius;
            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position, radius, playerHits, config.PlayerLayer, QueryTriggerInteraction.Ignore);

            if (hitCount == 0)
            {
                direction = Vector3.zero;
                return false;
            }

            Transform closestPlayer = playerHits[0].transform;
            float bestDistSq = (closestPlayer.position - transform.position).sqrMagnitude;
            for (int i = 1; i < hitCount; i++)
            {
                float distSq = (playerHits[i].transform.position - transform.position).sqrMagnitude;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    closestPlayer = playerHits[i].transform;
                }
            }

            Vector3 away = transform.position - closestPlayer.position;
            away.y = 0f;
            direction = away.sqrMagnitude > 0.001f ? away.normalized : transform.forward;
            return true;
        }

        public void ApplyKnockback(Vector3 impulse)
        {
            knockbackTimer = 0.25f;
            Body.AddForce(impulse, ForceMode.VelocityChange);
        }

        public void MoveTowards(Vector3 direction, float speed, string animationName)
        {
            if (knockbackTimer > 0f)
                return;

            Vector3 velocity = direction * speed;
            Body.linearVelocity = new Vector3(velocity.x, Body.linearVelocity.y, velocity.z);
            RotateTowards(direction);
            PlayAnimation(animationName);
        }

        public void RecoverUpright()
        {
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            if (flatForward.sqrMagnitude > 0.001f)
                RotateTowards(flatForward.normalized);
        }

        public void RecoverFromFlip()
        {
            Body.AddForce(Vector3.up * (4.5f * Body.mass), ForceMode.Impulse);
        }

        public void RotateTowardsUprightStep(float degreesPerSecond)
        {
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            Vector3 forward = flatForward.sqrMagnitude > 0.001f ? flatForward.normalized : Vector3.forward;

            Quaternion target = Quaternion.LookRotation(forward, Vector3.up);
            Body.MoveRotation(Quaternion.RotateTowards(Body.rotation, target, degreesPerSecond * Time.fixedDeltaTime));
        }

        public void RestoreUprightConstraints()
        {
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            if (flatForward.sqrMagnitude > 0.001f)
                Body.MoveRotation(Quaternion.LookRotation(flatForward.normalized, Vector3.up));

            Body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        public void PlayAnimation(string animationName)
        {
            if (animator == null || currentAnimation == animationName)
                return;

            currentAnimation = animationName;
            animator.Play(animationName);
        }

        public void SetAnimatorPaused(bool paused)
        {
            if (animator != null)
                animator.speed = paused ? 0f : 1f;
        }

        private void InitializeComponents()
        {
            Body = GetComponent<Rigidbody>();
            SheepObject = GetComponent<SheepObject>();
            RestoreUprightConstraints();

            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (animator != null)
                animator.applyRootMotion = false;
        }

        private void InitializeStates()
        {
            states = new Dictionary<SheepState, ISheepMovementState>
            {
                { SheepState.Idle, new SheepIdleState() },
                { SheepState.Flee, new SheepFleeState() },
                { SheepState.Held, new SheepHeldState() },
                { SheepState.Airborne, new SheepAirborneState() },
                { SheepState.Stunned, stunnedState },
                { SheepState.Delivered, new SheepDeliveredState() }
            };
        }

        private void RotateTowards(Vector3 direction)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            Body.MoveRotation(Quaternion.Slerp(Body.rotation, targetRotation, config.TurnSpeed * Time.fixedDeltaTime));
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, config.FleeRadius);
        }
    }
}
