using System.Collections.Generic;
using SheepYeet.Architecture.Domain;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Adapters.Sheep;
using SheepYeet.Infrastructure.Common;
using SheepYeet.Infrastructure.Config;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Bot
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class BotFarmerAI : MonoBehaviour
    {
        private const float DoubleFeverSpeedMultiplier = 1.45f;
        private const float InitialWarmupSeconds = 3.5f;
        private const float ComebackRageCooldownSeconds = 16f;
        private const int RingOutBonusPoints = 1000000;
        private const float AvoidRayHeight = 0.6f;
        private const float AvoidAngleDegrees = 35f;
        private const float StuckCheckInterval = 1.0f;
        private const float StuckMinDisplacementSq = 0.08f;
        private const float GroundCheckRadius = 0.28f;
        private const float SpeechBubbleDuration = 2.2f;
        private const float DampAnimSpeed = 10f;

        private static readonly int HorHash = Animator.StringToHash("Hor");
        private static readonly int VertHash = Animator.StringToHash("Vert");
        private static readonly int StateHash = Animator.StringToHash("State");
        private static readonly int IsJumpHash = Animator.StringToHash("IsJump");
        private static readonly Color NormalBubbleColor = new Color(1f, 0.55f, 0.25f, 1f);
        private static readonly Color RageBubbleColor = new Color(1f, 0.22f, 0.22f, 1f);
        private static readonly Color BotHatColor = new Color(0.55f, 0.25f, 0.12f, 1f);

        [Header("Scene References")]
        [SerializeField] private SO_BotConfig config;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform holdPoint;
        [SerializeField] private Transform weaponHoldPoint;
        [SerializeField] private Transform groundCheck;

        private readonly Collider[] weaponBuffer = new Collider[12];
        private Rigidbody rb;
        private CapsuleCollider botCollider;
        private string botName = "BOT PACO";
        private Transform corralTarget;
        private Transform[] humanPlayers;
        private DeliverSheepOperation humanDeliverOp;
        private DeliverSheepOperation botDeliverOp;
        private BotFarmerAI allyBot;
        private Vector3 spawnPosition;
        private bool isInitialized;
        private bool isRoundLocked;

        private BotState state = BotState.SearchSheep;
        private float stateTimer;
        private float pauseTimer;
        private float comebackRageCooldownTimer;
        private int aggroHits;
        private Transform rageTarget;
        private Vector3 rageSourcePosition;

        private SheepObject targetSheep;
        private SheepObject heldSheep;
        private Rigidbody heldBody;
        private Collider heldCollider;
        private float prevLinearDamping;
        private float prevAngularDamping;
        private bool prevFreezeRotation;

        private MeleeWeaponObject equippedWeapon;

        private float eventSpeedMultiplier = 1f;
        private bool isInvertedEventActive;
        private float stuckTimer;
        private Vector3 stuckSamplePosition;
        private bool isGrounded;

        private TextMeshPro statusText;
        private MeshRenderer bodyRenderer;
        private string activeSpeech;
        private float speechTimer;

        public SheepObject ReservedSheep => heldSheep != null ? heldSheep : targetSheep;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            botCollider = GetComponent<CapsuleCollider>();

            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            stuckSamplePosition = transform.position;
        }

        public void Initialize(
            string displayName,
            SO_BotConfig botConfig,
            Transform botCorralTarget,
            Transform[] players,
            DeliverSheepOperation humanOp,
            DeliverSheepOperation botOp,
            BotFarmerAI ally = null)
        {
            botName = string.IsNullOrWhiteSpace(displayName) ? "BOT PACO" : displayName;
            if (botConfig != null)
                config = botConfig;

            corralTarget = botCorralTarget;
            humanPlayers = players;
            humanDeliverOp = humanOp;
            botDeliverOp = botOp;
            allyBot = ally;
            spawnPosition = transform.position;
            isInitialized = config != null;
            isRoundLocked = false;
            state = BotState.SearchSheep;
            aggroHits = 0;
            pauseTimer = InitialWarmupSeconds;

            EnsureAnchorPoints();
            EnsureComedyCapsuleVisuals();
            EnsureSpeechBubble();
            Say("¡A trabajar!");
        }

        public void LockRound()
        {
            isRoundLocked = true;
            ReleaseHeldSheep(activateAbility: false);
            DropEquippedWeapon();
            if (rb != null)
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }

        public void HandleRingOut()
        {
            if (isRoundLocked)
                return;

            humanDeliverOp?.GrantBonusPoints(RingOutBonusPoints);
            RespawnAtSafePoint();
            Say("¡Volando voy!");
        }

        public void RespawnAtSafePoint()
        {
            ReleaseHeldSheep(activateAbility: false);
            DropEquippedWeapon();
            transform.position = spawnPosition + Vector3.up * 0.5f;
            if (rb != null)
                rb.linearVelocity = Vector3.zero;
            EnterState(BotState.SearchSheep);
            Say("¡Casi!");
        }

        public void NotifyEventState(string eventId, bool active)
        {
            if (eventId == "DoubleFever")
            {
                eventSpeedMultiplier = active ? DoubleFeverSpeedMultiplier : 1f;
                if (active)
                    Say("¡TURBO!");
            }
            else if (eventId == "InvertedControls")
            {
                isInvertedEventActive = active;
                if (active)
                    Say("¿Qué me pasa?");
            }
        }

        public void TakeHit(bool fromPlayer, Vector3 impulse, Transform attackerTransform = null)
        {
            if (!isInitialized || isRoundLocked)
                return;

            ReleaseHeldSheep(activateAbility: false);
            DropEquippedWeapon();

            if (rb != null)
                rb.AddForce(impulse, ForceMode.VelocityChange);

            if (fromPlayer)
            {
                aggroHits++;
                rageSourcePosition = attackerTransform != null ? attackerTransform.position : transform.position;
                rageTarget = attackerTransform != null ? attackerTransform : FindClosestHumanPlayer(rageSourcePosition);
            }

            state = BotState.Stunned;
            stateTimer = config.StunDuration;
            targetSheep = null;
            Say(fromPlayer ? "¡Oye!" : "¡Ay!");
        }

        public void JoinRage(Transform target)
        {
            if (!isInitialized || isRoundLocked || state == BotState.Stunned || target == null)
                return;

            if (state == BotState.CarryToCorral)
                ReleaseHeldSheep(activateAbility: false);

            rageTarget = target;
            EnterState(BotState.Enraged);
            stateTimer = config.MaxRageSeconds;
            Say("¡Voy!");
        }

        private void OnDisable()
        {
            ReleaseHeldSheep(activateAbility: false);
            DropEquippedWeapon();
        }

        private void FixedUpdate()
        {
            if (!isInitialized || isRoundLocked)
                return;

            UpdateGroundedState();
            if (comebackRageCooldownTimer > 0f)
                comebackRageCooldownTimer -= Time.fixedDeltaTime;

            BotPacing pacing = EvaluateCurrentPacing();

            if (pauseTimer > 0f && state != BotState.Stunned && state != BotState.Enraged)
            {
                pauseTimer -= Time.fixedDeltaTime;
                BrakeHorizontally();
                UpdateAnimator(Vector3.zero, pacing.SpeedMultiplier);
                return;
            }

            switch (state)
            {
                case BotState.SearchSheep:
                    TickSearchSheep(pacing);
                    break;
                case BotState.CarryToCorral:
                    TickCarryToCorral(pacing);
                    break;
                case BotState.Enraged:
                    TickEnraged(pacing);
                    break;
                case BotState.Stunned:
                    TickStunned();
                    break;
            }

            UpdateAnimator(new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z), pacing.SpeedMultiplier);
        }

        private void LateUpdate()
        {
            if (speechTimer > 0f)
            {
                speechTimer -= Time.deltaTime;
                if (speechTimer <= 0f)
                {
                    activeSpeech = null;
                    RefreshBubbleText();
                }
            }

            if (statusText == null || Camera.main == null)
                return;

            Vector3 toCamera = Camera.main.transform.position - statusText.transform.position;
            toCamera.y = 0f;
            if (toCamera.sqrMagnitude > 0.001f)
                statusText.transform.rotation = Quaternion.LookRotation(-toCamera.normalized, Vector3.up);
        }

        private void TickSearchSheep(BotPacing pacing)
        {
            if (TryTriggerComebackRage(pacing))
                return;

            if (!IsValidTargetSheep(targetSheep))
                targetSheep = FindBestSheep();

            if (targetSheep == null)
            {
                BrakeHorizontally();
                return;
            }

            float speed = config.BaseMoveSpeed * pacing.SpeedMultiplier * eventSpeedMultiplier;
            MoveTowardsTarget(targetSheep.transform.position, speed);

            if (HorizontalDistance(transform.position, targetSheep.transform.position) <= config.GrabDistance)
                GrabSheep(targetSheep);
        }

        private bool TryTriggerComebackRage(BotPacing pacing)
        {
            if (!pacing.TriggerComebackRage || comebackRageCooldownTimer > 0f)
                return false;

            if (allyBot != null && allyBot.state == BotState.Enraged)
                return false;

            Transform target = FindClosestHumanPlayer(transform.position);
            if (target == null)
                return false;

            comebackRageCooldownTimer = ComebackRageCooldownSeconds;
            targetSheep = null;
            rageTarget = target;
            EnterState(BotState.Enraged);
            stateTimer = config.MaxRageSeconds;
            Say("¡Deja de abusar!");
            return true;
        }

        private void TickCarryToCorral(BotPacing pacing)
        {
            if (heldSheep == null || heldBody == null)
            {
                EnterState(BotState.SearchSheep);
                return;
            }

            if (holdPoint != null)
            {
                Vector3 toHold = holdPoint.position - heldBody.position;
                heldBody.linearVelocity = toHold * config.HoldSmoothSpeed;
            }

            if (corralTarget == null)
                return;

            float speed = config.BaseMoveSpeed * pacing.SpeedMultiplier * eventSpeedMultiplier * 0.92f;
            MoveTowardsTarget(corralTarget.position, speed);

            float distToCorral = HorizontalDistance(transform.position, corralTarget.position);
            if (distToCorral <= config.ThrowTriggerDistance && HasClearThrowPath(corralTarget, distToCorral))
                ThrowHeldSheep(pacing.ReactionPauseSeconds, distToCorral);
        }

        private bool HasClearThrowPath(Transform target, float horizontalDist)
        {
            Vector3 origin = transform.position + Vector3.up * 1.25f;
            Vector3 aimPoint = target.position + Vector3.up * 1.45f;
            Vector3 toTarget = aimPoint - origin;
            float dist = toTarget.magnitude;
            if (dist <= 0.1f)
                return true;

            if (!Physics.SphereCast(origin, 0.52f, toTarget / dist, out RaycastHit hit, dist, config.ObstacleMask, QueryTriggerInteraction.Ignore))
                return true;

            if (target.parent != null && hit.transform.IsChildOf(target.parent))
                return true;

            // Avoid launching directly into a nearby obstacle like a tree, bale, or box
            return hit.distance > 2.2f && horizontalDist <= 3.6f;
        }

        private void TickEnraged(BotPacing pacing)
        {
            stateTimer -= Time.fixedDeltaTime;
            if (stateTimer <= 0f)
            {
                FinishRage();
                return;
            }

            if (rageTarget == null || !rageTarget.gameObject.activeInHierarchy)
                rageTarget = FindClosestHumanPlayer(transform.position);

            if (rageTarget == null)
            {
                FinishRage();
                return;
            }

            if (equippedWeapon == null)
                TryGrabNearbyWeapon();

            float speed = config.BaseMoveSpeed * Mathf.Max(1.05f, pacing.SpeedMultiplier * 1.12f) * eventSpeedMultiplier;
            MoveTowardsTarget(rageTarget.position, speed);

            if (HorizontalDistance(transform.position, rageTarget.position) <= config.MeleeAttackRange)
                StrikeHumanPlayer(rageTarget);
        }

        private void TickStunned()
        {
            stateTimer -= Time.fixedDeltaTime;
            BrakeHorizontally();

            if (stateTimer > 0f)
                return;

            if (aggroHits >= config.AggroThreshold)
            {
                TriggerRage();
                return;
            }

            EnterState(BotState.SearchSheep);
        }

        private void TriggerRage()
        {
            if (rageTarget == null || !rageTarget.gameObject.activeInHierarchy)
                rageTarget = FindClosestHumanPlayer(rageSourcePosition);

            if (rageTarget == null)
            {
                aggroHits = 0;
                EnterState(BotState.SearchSheep);
                return;
            }

            EnterState(BotState.Enraged);
            stateTimer = config.MaxRageSeconds;
            Say("¡A por este!");

            if (allyBot != null && Random.value < config.DuoRageChance)
                allyBot.JoinRage(rageTarget);
        }

        private void FinishRage()
        {
            aggroHits = 0;
            rageTarget = null;
            DropEquippedWeapon();
            EnterState(BotState.SearchSheep);
        }

        private void GrabSheep(SheepObject sheep)
        {
            Rigidbody targetBody = sheep.GetComponent<Rigidbody>();
            if (targetBody == null || targetBody.isKinematic || sheep.IsHeld || sheep.Model.IsDelivered)
            {
                targetSheep = null;
                return;
            }

            heldBody = targetBody;
            heldSheep = sheep;
            heldCollider = sheep.GetComponent<Collider>();
            targetSheep = null;

            prevLinearDamping = heldBody.linearDamping;
            prevAngularDamping = heldBody.angularDamping;
            prevFreezeRotation = heldBody.freezeRotation;
            heldBody.useGravity = false;
            heldBody.linearDamping = 10f;
            heldBody.angularDamping = 10f;
            heldBody.freezeRotation = true;

            if (botCollider != null && heldCollider != null)
                Physics.IgnoreCollision(botCollider, heldCollider, true);

            heldSheep.OnEscapeRequested += HandleSheepEscape;
            heldSheep.NotifyGrabbed();

            pauseTimer = Random.Range(config.MinMicroPause, config.MaxMicroPause) * 0.55f;
            EnterState(BotState.CarryToCorral);
            Say("¡Mía!");
        }

        private void ThrowHeldSheep(float reactionPauseSeconds, float distanceToCorral)
        {
            Rigidbody bodyToThrow = heldBody;
            Vector3 toCorral = corralTarget != null
                ? corralTarget.position - transform.position
                : transform.forward;
            toCorral.y = 0f;

            Vector3 dir = toCorral.sqrMagnitude > 0.001f ? toCorral.normalized : transform.forward;
            float noise = config.AimNoiseDegrees * (isInvertedEventActive ? 2.6f : 1f);
            dir = Quaternion.Euler(0f, Random.Range(-noise, noise), 0f) * dir;

            ReleaseHeldSheep(activateAbility: true);

            if (bodyToThrow != null)
            {
                float distanceFactor = Mathf.Clamp01(distanceToCorral / Mathf.Max(1f, config.ThrowTriggerDistance));
                float scaledForce = Mathf.Lerp(7.4f, config.ThrowForce, distanceFactor);
                Vector3 impulse = dir * scaledForce + Vector3.up * config.UpwardThrowForce;
                bodyToThrow.AddForce(impulse, ForceMode.Impulse);
            }

            pauseTimer = reactionPauseSeconds + Random.Range(0f, config.MinMicroPause);
            EnterState(BotState.SearchSheep);
            Say("¡Allá va!");
        }

        private void ReleaseHeldSheep(bool activateAbility)
        {
            if (botCollider != null && heldCollider != null)
                Physics.IgnoreCollision(botCollider, heldCollider, false);

            if (heldBody != null)
            {
                heldBody.useGravity = true;
                heldBody.linearDamping = prevLinearDamping;
                heldBody.angularDamping = prevAngularDamping;
                heldBody.freezeRotation = prevFreezeRotation;
            }

            SheepObject released = heldSheep;
            heldBody = null;
            heldCollider = null;
            heldSheep = null;

            if (released != null)
            {
                released.OnEscapeRequested -= HandleSheepEscape;
                if (released.gameObject.activeInHierarchy && released.gameObject.scene.isLoaded)
                    released.NotifyReleased(false, activateAbility);
            }
        }

        private void HandleSheepEscape()
        {
            ReleaseHeldSheep(activateAbility: false);
            if (state == BotState.CarryToCorral)
                EnterState(BotState.SearchSheep);
        }

        private void TryGrabNearbyWeapon()
        {
            if (weaponHoldPoint == null)
                return;

            int count = Physics.OverlapSphereNonAlloc(
                transform.position, config.WeaponSearchRadius, weaponBuffer, config.WeaponMask, QueryTriggerInteraction.Ignore);

            MeleeWeaponObject closest = null;
            float closestDistSq = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                MeleeWeaponObject candidate = weaponBuffer[i].GetComponentInParent<MeleeWeaponObject>();
                if (candidate == null || candidate.Config == null || !weaponBuffer[i].enabled)
                    continue;

                float distSq = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distSq < closestDistSq)
                {
                    closestDistSq = distSq;
                    closest = candidate;
                }
            }

            if (closest == null)
                return;

            equippedWeapon = closest;
            equippedWeapon.SetEquipped(true, weaponHoldPoint);
            Say("¡Verás!");
        }

        private void DropEquippedWeapon()
        {
            if (equippedWeapon == null)
                return;

            Vector3 dropPos = transform.position + transform.forward * 0.8f + Vector3.up * 0.5f;
            equippedWeapon.Drop(dropPos, Vector3.up * 2f);
            equippedWeapon = null;
        }

        private void StrikeHumanPlayer(Transform target)
        {
            Vector3 dir = target.position - transform.position;
            dir.y = 0f;
            dir = dir.sqrMagnitude > 0.001f ? dir.normalized : transform.forward;

            PlayerMovement playerMove = target.GetComponent<PlayerMovement>();
            Rigidbody playerBody = target.GetComponent<Rigidbody>();
            if (playerMove != null)
                playerMove.ApplyKnockback(config.PlayerKnockbackDuration);

            target.GetComponent<PlayerGrab>()?.ForceDrop();

            if (playerBody != null)
            {
                Vector3 impulse = dir * config.MeleeHitForce + Vector3.up * config.MeleeUpwardForce;
                playerBody.AddForce(impulse, ForceMode.VelocityChange);
            }

            if (equippedWeapon != null)
                equippedWeapon.PlayHitFeedback(target.position + Vector3.up);

            Say("¡Toma!");
            FinishRage();
        }

        private SheepObject FindBestSheep()
        {
            IReadOnlyList<SheepMovement> all = SheepMovement.Active;
            SheepObject best = null;
            float bestScore = float.MaxValue;
            SheepObject allyReserved = allyBot != null ? allyBot.ReservedSheep : null;

            for (int i = 0; i < all.Count; i++)
            {
                SheepMovement m = all[i];
                if (m == null || m.IsGoat || m.SheepObject == null)
                    continue;

                SheepObject candidate = m.SheepObject;
                if (!IsValidTargetSheep(candidate))
                    continue;

                float dist = HorizontalDistance(transform.position, candidate.transform.position);
                bool isRelayNearby = dist <= config.GroundRelayRadius &&
                                     (allyBot == null || HorizontalDistance(allyBot.transform.position, candidate.transform.position) > dist + 1.2f);

                if (candidate == allyReserved && !isRelayNearby)
                    continue;

                float score = dist;
                if (isRelayNearby)
                    score *= 0.65f;
                if (candidate.Model.Type == SheepType.Golden)
                    score *= 0.85f;

                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            return best;
        }

        private bool IsValidTargetSheep(SheepObject candidate)
        {
            if (candidate == null || !candidate.gameObject.activeInHierarchy)
                return false;
            if (candidate.IsHeld || candidate.Model.IsDelivered)
                return false;

            SheepMovement move = candidate.GetComponent<SheepMovement>();
            if (move != null && move.IsGoat)
                return false;

            return candidate.transform.position.y - transform.position.y <= config.MaxHeightReachDifference;
        }

        private void MoveTowardsTarget(Vector3 targetPos, float speed)
        {
            Vector3 desired = ComputeSteerDirection(targetPos);
            Vector3 targetVelocity = desired * speed;
            Vector3 currentHoriz = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 nextHoriz = Vector3.MoveTowards(currentHoriz, targetVelocity, config.Acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector3(nextHoriz.x, rb.linearVelocity.y, nextHoriz.z);

            if (desired.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(desired, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, config.TurnSpeed * Time.fixedDeltaTime);
            }

            HandleStuckRecovery(desired);
        }

        private Vector3 ComputeSteerDirection(Vector3 targetPos)
        {
            Vector3 flat = targetPos - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.001f)
                return Vector3.zero;

            Vector3 dir = flat.normalized;
            if (isInvertedEventActive)
            {
                float wobble = Mathf.Sin(Time.time * 4.5f) * 24f;
                dir = Quaternion.Euler(0f, wobble, 0f) * dir;
            }

            Vector3 rayOrigin = transform.position + Vector3.up * AvoidRayHeight;
            if (!Physics.Raycast(rayOrigin, dir, config.ObstacleAvoidDistance, config.ObstacleMask, QueryTriggerInteraction.Ignore))
                return dir;

            Vector3 rightDir = Quaternion.Euler(0f, AvoidAngleDegrees, 0f) * dir;
            if (!Physics.Raycast(rayOrigin, rightDir, config.ObstacleAvoidDistance, config.ObstacleMask, QueryTriggerInteraction.Ignore))
                return rightDir;

            Vector3 leftDir = Quaternion.Euler(0f, -AvoidAngleDegrees, 0f) * dir;
            if (!Physics.Raycast(rayOrigin, leftDir, config.ObstacleAvoidDistance, config.ObstacleMask, QueryTriggerInteraction.Ignore))
                return leftDir;

            return Vector3.Cross(Vector3.up, dir).normalized;
        }

        private void HandleStuckRecovery(Vector3 desiredDir)
        {
            if (desiredDir.sqrMagnitude < 0.01f)
            {
                stuckTimer = 0f;
                return;
            }

            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer < StuckCheckInterval)
                return;

            stuckTimer = 0f;
            float movedSq = (transform.position - stuckSamplePosition).sqrMagnitude;
            stuckSamplePosition = transform.position;

            if (movedSq >= StuckMinDisplacementSq || !isGrounded)
                return;

            Vector3 sidestep = Vector3.Cross(Vector3.up, desiredDir) * (Random.value < 0.5f ? 3f : -3f);
            rb.AddForce(Vector3.up * config.JumpImpulse + sidestep, ForceMode.VelocityChange);
        }

        private void BrakeHorizontally()
        {
            Vector3 current = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 next = Vector3.MoveTowards(current, Vector3.zero, config.Acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector3(next.x, rb.linearVelocity.y, next.z);
        }

        private void UpdateGroundedState()
        {
            Vector3 origin = groundCheck != null ? groundCheck.position : transform.position + Vector3.down * 0.9f;
            isGrounded = Physics.CheckSphere(origin, GroundCheckRadius, config.GroundMask, QueryTriggerInteraction.Ignore);
        }

        private void UpdateAnimator(Vector3 horizontalVelocity, float speedMultiplier)
        {
            if (animator == null)
                return;

            float maxSpeed = Mathf.Max(1f, config.BaseMoveSpeed * speedMultiplier);
            Vector3 local = transform.InverseTransformDirection(horizontalVelocity) / maxSpeed;
            float targetState = Mathf.Clamp01(local.magnitude);
            float step = Time.fixedDeltaTime * DampAnimSpeed;

            animator.SetFloat(HorHash, Mathf.MoveTowards(animator.GetFloat(HorHash), local.x, step));
            animator.SetFloat(VertHash, Mathf.MoveTowards(animator.GetFloat(VertHash), local.z, step));
            animator.SetFloat(StateHash, Mathf.MoveTowards(animator.GetFloat(StateHash), targetState, step));
            animator.SetBool(IsJumpHash, !isGrounded);
        }

        private BotPacing EvaluateCurrentPacing()
        {
            int humanScore = humanDeliverOp != null ? humanDeliverOp.CurrentScore.TotalScore : 0;
            int botScore = botDeliverOp != null ? botDeliverOp.CurrentScore.TotalScore : 0;
            return BotPacingCalculator.Evaluate(botScore, humanScore);
        }

        private Transform FindClosestHumanPlayer(Vector3 referencePosition)
        {
            if (humanPlayers == null)
                return null;

            Transform best = null;
            float bestSq = float.MaxValue;
            for (int i = 0; i < humanPlayers.Length; i++)
            {
                Transform p = humanPlayers[i];
                if (p == null || !p.gameObject.activeInHierarchy)
                    continue;

                float sq = (p.position - referencePosition).sqrMagnitude;
                if (sq < bestSq)
                {
                    bestSq = sq;
                    best = p;
                }
            }

            return best;
        }

        private void EnterState(BotState next)
        {
            state = next;
            RefreshBubbleText();
        }

        private void EnsureSpeechBubble()
        {
            if (statusText != null)
                return;

            GameObject labelGo = new GameObject("BotSpeechLabel");
            labelGo.transform.SetParent(transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 2.15f, 0f);
            statusText = labelGo.AddComponent<TextMeshPro>();
            statusText.rectTransform.sizeDelta = new Vector2(10f, 3f);
            statusText.textWrappingMode = TextWrappingModes.NoWrap;
            statusText.alignment = TextAlignmentOptions.Center;
            statusText.fontSize = 3.2f;
            statusText.fontStyle = FontStyles.Bold;
            statusText.outlineWidth = 0.22f;
            statusText.outlineColor = Color.black;
        }

        private void EnsureAnchorPoints()
        {
            if (holdPoint == null)
                holdPoint = CreateChildPoint("HoldPoint", new Vector3(0f, 0.25f, 1.5f));
            if (weaponHoldPoint == null)
                weaponHoldPoint = CreateChildPoint("WeaponHoldPoint", new Vector3(0.42f, 0.05f, 0.6f));
            if (groundCheck == null)
                groundCheck = CreateChildPoint("GroundCheck", new Vector3(0f, -1f, 0f));
        }

        private Transform CreateChildPoint(string childName, Vector3 localPos)
        {
            Transform existing = transform.Find(childName);
            if (existing != null)
                return existing;

            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        private void EnsureComedyCapsuleVisuals()
        {
            bodyRenderer = CapsuleFarmerVisuals.BuildCapsuleVisual(transform, NormalBubbleColor, BotHatColor);
            RefreshBodyColor();
        }

        private void RefreshBodyColor()
        {
            Color targetColor = state == BotState.Enraged ? RageBubbleColor : NormalBubbleColor;
            CapsuleFarmerVisuals.SetBodyColor(bodyRenderer, targetColor);
        }

        private void Say(string phrase)
        {
            activeSpeech = phrase;
            speechTimer = SpeechBubbleDuration;
            RefreshBubbleText();
        }

        private void RefreshBubbleText()
        {
            RefreshBodyColor();
            if (statusText == null)
                return;

            statusText.color = state == BotState.Enraged ? RageBubbleColor : NormalBubbleColor;
            statusText.text = string.IsNullOrEmpty(activeSpeech)
                ? botName
                : $"{botName}\n<color=#FFFFFF><size=85%>\"{activeSpeech}\"</size></color>";
        }

        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
