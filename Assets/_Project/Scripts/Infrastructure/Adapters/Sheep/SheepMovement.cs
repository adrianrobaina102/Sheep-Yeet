using SheepYeet.Infrastructure.Common;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SheepMovement : MonoBehaviour
    {
        private const string WalkAnimation = "walk_forward";
        private const string RunAnimation = "run_forward";
        private const string IdleAnimation = "idle";
        private const float IdleChance = 0.25f;
        private const float FleeExitMultiplier = 1.8f;

        [SerializeField] private SO_SheepConfig config;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform groundCheck;
        [SerializeField, Min(0.05f)] private float groundCheckRadius = 0.25f;

        private readonly Collider[] playerHits = new Collider[1];
        private Rigidbody rb;
        private Vector3 wanderDirection;
        private float wanderTimer;
        private string currentAnimation;
        private bool isFleeing;

        private void Awake()
        {
            InitializeComponents();
            PickNextWanderState();
        }

        private void FixedUpdate()
        {
            if (!CanMoveOnGround())
            {
                isFleeing = false;
                if (rb.useGravity)
                {
                    rb.constraints = RigidbodyConstraints.None;
                    PlayAnimation(IdleAnimation);
                }
                SetAnimatorPaused(!rb.useGravity);
                return;
            }

            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            SetAnimatorPaused(false);

            if (TryGetFleeDirection(out Vector3 fleeDirection))
            {
                isFleeing = true;
                MoveTowards(fleeDirection, config.FleeSpeed, RunAnimation);
                return;
            }

            isFleeing = false;
            UpdateWander();
        }

        private void InitializeComponents()
        {
            rb = GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (animator != null)
                animator.applyRootMotion = false;
        }

        private bool CanMoveOnGround()
        {
            return config != null &&
                   rb.useGravity &&
                   GroundChecker.IsGrounded(groundCheck, transform, groundCheckRadius, config.GroundLayer);
        }

        private bool TryGetFleeDirection(out Vector3 direction)
        {
            float checkRadius = isFleeing ? config.FleeRadius * FleeExitMultiplier : config.FleeRadius;
            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                checkRadius,
                playerHits,
                config.PlayerLayer,
                QueryTriggerInteraction.Ignore);

            if (hitCount == 0)
            {
                direction = Vector3.zero;
                return false;
            }

            Vector3 away = transform.position - playerHits[0].transform.position;
            away.y = 0f;
            direction = away.sqrMagnitude > 0.001f ? away.normalized : transform.forward;
            return true;
        }

        private void UpdateWander()
        {
            wanderTimer -= Time.fixedDeltaTime;
            if (wanderTimer <= 0f)
                PickNextWanderState();

            if (wanderDirection.sqrMagnitude > 0.001f)
            {
                MoveTowards(wanderDirection, config.WalkSpeed, WalkAnimation);
                return;
            }

            RecoverUpright();
            PlayAnimation(IdleAnimation);
        }

        private void RecoverUpright()
        {
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            if (flatForward.sqrMagnitude > 0.001f)
                RotateTowards(flatForward.normalized);
        }

        private void PickNextWanderState()
        {
            wanderTimer = config != null ? config.WanderInterval : 3f;

            if (Random.value < IdleChance)
            {
                wanderDirection = Vector3.zero;
                return;
            }

            Vector2 randomCircle = Random.insideUnitCircle.normalized;
            wanderDirection = new Vector3(randomCircle.x, 0f, randomCircle.y);
        }

        private void MoveTowards(Vector3 direction, float speed, string animationName)
        {
            ApplyHorizontalVelocity(direction, speed);
            RotateTowards(direction);
            PlayAnimation(animationName);
        }

        private void ApplyHorizontalVelocity(Vector3 direction, float speed)
        {
            Vector3 velocity = direction * speed;
            rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
        }

        private void RotateTowards(Vector3 direction)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, config.TurnSpeed * Time.fixedDeltaTime));
        }

        private void PlayAnimation(string animationName)
        {
            if (animator == null || currentAnimation == animationName)
                return;

            currentAnimation = animationName;
            animator.Play(animationName);
        }

        private void SetAnimatorPaused(bool paused)
        {
            if (animator != null)
                animator.speed = paused ? 0f : 1f;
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
