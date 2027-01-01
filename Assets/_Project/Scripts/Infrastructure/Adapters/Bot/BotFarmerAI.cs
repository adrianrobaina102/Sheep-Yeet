using System.Collections.Generic;
using SheepYeet.Architecture.Domain;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Architecture.Operations.Round;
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
        private enum CarryIntent
        {
            DeliverOwn = 0,
            EjectGoat = 1,
            SabotageOpponent = 2
        }

        private const int PlayerLayerBit = 1 << 8;
        private const float DoubleFeverSpeedMultiplier = 1.45f;
        private const float ExplosiveSabotageSpeedMultiplier = 1.35f;
        private const float InitialWarmupSeconds = 1.8f;
        private const float ComebackRageCooldownSeconds = 26f;
        private const float ComebackRageMaxDistance = 6f;
        private const float MaxEffectiveRageSeconds = 3.5f;
        private const float RageAbandonElapsedSeconds = 2.0f;
        private const float RageAbandonDistance = 7.5f;
        private const float BotCorralGoatRadius = 4.8f;
        private const float GoatRejectCooldownSeconds = 4.5f;
        private const float AllySeparationRadius = 2.15f;
        private const float AllySeparationWeight = 0.75f;
        private const float GoatDunkChance = 0.4f;
        private const float InitialTrollDelaySeconds = 22f;
        private const float TrollPlayCooldownSeconds = 18f;
        private const float OccasionalTrollCooldownSeconds = 20f;
        private const float TrollRetryCooldownSeconds = 5f;
        private const float OccasionalGoatTrollChance = 0.18f;
        private const float WinningGoatTrollChance = 0.4f;
        private const float DesperateTrollCooldownSeconds = 32f;
        private const float DesperateExplosiveChance = 0.35f;
        private const int MaxExplosiveSabotageAttemptsPerRound = 2;
        private const int DesperateDeficitThreshold = 350;
        private const int WinningLeadThreshold = 250;
        private const float TrollMaxSearchRange = 16f;
        private const float OccasionalGoatSearchRange = 12f;
        private const float MaxGoatCarrySeconds = 6.5f;
        private const float MaxExplosiveSabotageCarrySeconds = 10f;
        private const float MaxExplosiveFallbackThrowDistance = 9f;
        private const float OwnExplosiveDropDistance = 4.5f;
        private const float FinalStretchSeconds = 25f;
        private const float RevengeStealWindowSeconds = 14f;
        private const float RetargetIntervalSeconds = 0.45f;
        private const float RetargetHysteresisMeters = 2.0f;
        private const float NormalStealDistancePenalty = 13f;
        private const float BehindStealDistancePenalty = 9f;
        private const float RevengeStealDistancePenalty = 1.5f;
        private const int RingOutBonusPoints = 509;
        private const float RingOutCooldownSeconds = 4.5f;
        private const float RingOutPlayerHitWindowSeconds = 4.0f;
        private const float AvoidRayHeight = 0.35f;
        private const float LowFenceRayHeight = -0.55f;
        private const float LowFenceHopDistance = 1.55f;
        private const float LowFenceHopCooldownSeconds = 0.65f;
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
        private readonly RaycastHit[] throwCastBuffer = new RaycastHit[12];
        private Rigidbody rb;
        private CapsuleCollider botCollider;
        private string botName = "BOT PACO";
        private Transform corralTarget;
        private Transform humanCorralTarget;
        private Transform[] humanPlayers;
        private DeliverSheepOperation humanDeliverOp;
        private DeliverSheepOperation botDeliverOp;
        private RoundTimerOperation roundTimerOp;
        private BotFarmerAI allyBot;
        private Vector3 spawnPosition;
        private bool isInitialized;
        private bool isRoundLocked;

        private BotState state = BotState.SearchSheep;
        private float stateTimer;
        private float pauseTimer;
        private float comebackRageCooldownTimer;
        private float lastEjectedGoatTimer;
        private float trollCooldownTimer = InitialTrollDelaySeconds;
        private float goatCarryTimer;
        private float revengeStealWindowTimer;
        private float ringOutCooldownTimer;
        private float lastPlayerHitTime = -100f;
        private float fenceHopCooldownTimer;
        private float retargetTimer;
        private float stunImmunityTimer;
        private int aggroHits;
        private int explosiveSabotageAttempts;
        private Transform rageTarget;
        private Vector3 rageSourcePosition;

        private SheepObject targetSheep;
        private SheepObject heldSheep;
        private SheepObject lastEjectedGoat;
        private CarryIntent carryIntent = CarryIntent.DeliverOwn;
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
        public bool IsHandlingGoat => carryIntent == CarryIntent.EjectGoat || IsGoatObject(ReservedSheep);
        public bool IsSabotagingOpponent => carryIntent == CarryIntent.SabotageOpponent;
        public bool IsTargetingOpponentCorral => ReservedSheep != null && ReservedSheep.Model.IsDelivered && ReservedSheep.DeliveredOwnerIndex == 0;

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
            BotFarmerAI ally = null,
            Transform playerCorralTarget = null,
            RoundTimerOperation roundTimerOperation = null)
        {
            botName = string.IsNullOrWhiteSpace(displayName) ? "BOT PACO" : displayName;
            if (botConfig != null)
                config = botConfig;

            corralTarget = botCorralTarget;
            humanCorralTarget = playerCorralTarget;
            humanPlayers = players;
            humanDeliverOp = humanOp;
            botDeliverOp = botOp;
            roundTimerOp = roundTimerOperation;
            allyBot = ally;
            spawnPosition = transform.position;
            isInitialized = config != null;
            isRoundLocked = false;
            state = BotState.SearchSheep;
            carryIntent = CarryIntent.DeliverOwn;
            aggroHits = 0;
            explosiveSabotageAttempts = 0;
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

        public bool HandleRingOut()
        {
            if (isRoundLocked)
                return false;

            bool hitRecentlyByPlayer = lastPlayerHitTime >= 0f && (Time.time - lastPlayerHitTime) <= RingOutPlayerHitWindowSeconds;
            bool grantBonus = hitRecentlyByPlayer && ringOutCooldownTimer <= 0f;
            if (grantBonus)
            {
                humanDeliverOp?.GrantBonusPoints(RingOutBonusPoints);
                ringOutCooldownTimer = RingOutCooldownSeconds;
            }

            lastPlayerHitTime = -100f;
            RespawnAtSafePoint(grantBonus ? "¡No vuelve a pasar!" : "¡Uy, me salí!");
            return grantBonus;
        }

        public void RespawnAtSafePoint(string customPhrase = "¡Casi!")
        {
            ReleaseHeldSheep(activateAbility: false);
            DropEquippedWeapon();
            transform.position = spawnPosition + Vector3.up * 0.5f;
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            EnterState(BotState.SearchSheep);
            Say(customPhrase);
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

        public void TakeHit(bool fromPlayer, Vector3 impulse, Transform attackerTransform = null, float extraStunSeconds = 0f)
        {
            if (!isInitialized || isRoundLocked)
                return;

            if (fromPlayer)
                lastPlayerHitTime = Time.time;

            if (fromPlayer && stunImmunityTimer > 0f)
            {
                if (rb != null)
                    rb.AddForce(impulse, ForceMode.VelocityChange);
                return;
            }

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

            float stunDuration = config.StunDuration + Mathf.Max(0f, extraStunSeconds);
            state = BotState.Stunned;
            stateTimer = stunDuration;
            if (fromPlayer)
                stunImmunityTimer = stunDuration + 0.7f;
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
            stateTimer = Mathf.Min(config.MaxRageSeconds, MaxEffectiveRageSeconds);
            Say("¡Voy!");
        }

        public void NotifyCorralTheft(SheepObject stolenSheep, Vector3 stealPos, bool escalateToRage)
        {
            if (!isInitialized || isRoundLocked)
                return;

            aggroHits++;
            rageSourcePosition = stealPos;
            rageTarget = FindClosestHumanPlayer(stealPos);

            if (escalateToRage || aggroHits >= config.AggroThreshold)
            {
                if (escalateToRage && allyBot == null)
                    revengeStealWindowTimer = RevengeStealWindowSeconds;

                if (state == BotState.Stunned)
                    return;

                if (carryIntent == CarryIntent.EjectGoat || (carryIntent == CarryIntent.SabotageOpponent && IsGoatObject(heldSheep)))
                    return;

                if (state == BotState.CarryToCorral)
                    ReleaseHeldSheep(activateAbility: false);

                if (rageTarget != null)
                {
                    EnterState(BotState.SearchSheep);
                    TriggerRage(allowDuo: false);
                    Say("¡Deja mi corral!");
                    return;
                }
            }

            if (state == BotState.SearchSheep && stolenSheep != null && !stolenSheep.Model.IsDelivered && !stolenSheep.IsHeld)
            {
                targetSheep = stolenSheep;
                Say("¡Eh, ladrón!");
                return;
            }

            Say("¡Eh, suelta eso!");
        }

        public void NotifyAllyCorralRevenge()
        {
            if (!isInitialized || isRoundLocked || humanCorralTarget == null)
                return;

            revengeStealWindowTimer = RevengeStealWindowSeconds;
            if (state == BotState.SearchSheep && !IsSabotagingOpponent)
            {
                targetSheep = null;
                retargetTimer = 0f;
                Say("¡Ojo por ojo!");
            }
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
            if (lastEjectedGoatTimer > 0f)
                lastEjectedGoatTimer -= Time.fixedDeltaTime;
            if (trollCooldownTimer > 0f)
                trollCooldownTimer -= Time.fixedDeltaTime;
            if (revengeStealWindowTimer > 0f)
                revengeStealWindowTimer -= Time.fixedDeltaTime;
            if (ringOutCooldownTimer > 0f)
                ringOutCooldownTimer -= Time.fixedDeltaTime;
            if (fenceHopCooldownTimer > 0f)
                fenceHopCooldownTimer -= Time.fixedDeltaTime;
            if (stunImmunityTimer > 0f)
                stunImmunityTimer -= Time.fixedDeltaTime;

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

            SheepObject threatGoat = FindThreatGoatInOwnCorral();
            if (threatGoat != null && targetSheep != threatGoat)
            {
                bool dunk = !IsFinalStretch() && GetScoreDelta() >= 0 && Random.value < GoatDunkChance;
                carryIntent = dunk ? CarryIntent.SabotageOpponent : CarryIntent.EjectGoat;
                targetSheep = threatGoat;
                Say(dunk ? "¡Esta va pa ti!" : "¡Fuera cabra!");
            }

            if (!IsValidAnimalTarget(targetSheep))
            {
                carryIntent = CarryIntent.DeliverOwn;
                retargetTimer = RetargetIntervalSeconds;
                targetSheep = threatGoat != null
                    ? threatGoat
                    : (TryPickTrollTarget() ?? FindBestSheep());
            }
            else if (threatGoat == null && carryIntent == CarryIntent.DeliverOwn && !IsGoatObject(targetSheep))
            {
                retargetTimer -= Time.fixedDeltaTime;
                if (retargetTimer <= 0f)
                {
                    retargetTimer = RetargetIntervalSeconds;
                    TrySwitchToBetterSheep();
                }
            }

            if (targetSheep == null)
            {
                BrakeHorizontally();
                return;
            }

            bool isExplosiveSabotage = carryIntent == CarryIntent.SabotageOpponent && !IsGoatObject(targetSheep);
            float speed = config.BaseMoveSpeed * pacing.SpeedMultiplier * eventSpeedMultiplier
                          * (isExplosiveSabotage ? ExplosiveSabotageSpeedMultiplier : 1f);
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
            if (target == null || HorizontalDistance(transform.position, target.position) > ComebackRageMaxDistance)
                return false;

            if (!target.TryGetComponent(out PlayerGrab grab) || !grab.IsHolding)
                return false;

            comebackRageCooldownTimer = ComebackRageCooldownSeconds;
            targetSheep = null;
            rageTarget = target;
            EnterState(BotState.Enraged);
            stateTimer = Mathf.Min(config.MaxRageSeconds, MaxEffectiveRageSeconds);
            Say("¡Deja de abusar!");
            return true;
        }

        private void TickCarryToCorral(BotPacing pacing)
        {
            if (heldSheep == null || heldBody == null)
            {
                carryIntent = CarryIntent.DeliverOwn;
                EnterState(BotState.SearchSheep);
                return;
            }

            if (holdPoint != null)
            {
                Vector3 toHold = holdPoint.position - heldBody.position;
                heldBody.linearVelocity = toHold * config.HoldSmoothSpeed;
            }

            bool carryingGoat = IsGoatObject(heldSheep);
            if (carryingGoat)
            {
                TickEjectGoat(pacing);
                return;
            }

            goatCarryTimer += Time.fixedDeltaTime;
            if (carryIntent == CarryIntent.SabotageOpponent && humanCorralTarget != null)
            {
                float sabSpeed = config.BaseMoveSpeed * pacing.SpeedMultiplier * eventSpeedMultiplier * ExplosiveSabotageSpeedMultiplier;
                MoveTowardsTarget(humanCorralTarget.position, sabSpeed);

                float distToHuman = HorizontalDistance(transform.position, humanCorralTarget.position);
                bool readyToBomb = distToHuman <= config.ThrowTriggerDistance && HasClearThrowPath(humanCorralTarget, distToHuman);
                if (readyToBomb)
                {
                    ThrowHeldSheepToward(humanCorralTarget, pacing.ReactionPauseSeconds, distToHuman, "¡Boom pa ti!", 1.08f);
                    return;
                }

                if (goatCarryTimer >= MaxExplosiveSabotageCarrySeconds)
                {
                    if (distToHuman <= MaxExplosiveFallbackThrowDistance)
                        ThrowHeldSheepToward(humanCorralTarget, pacing.ReactionPauseSeconds, distToHuman, "¡Boom pa ti!", 1.08f);
                    else
                        carryIntent = CarryIntent.DeliverOwn;
                }
                return;
            }

            if (corralTarget == null)
                return;

            float speed = config.BaseMoveSpeed * pacing.SpeedMultiplier * eventSpeedMultiplier;
            MoveTowardsTarget(corralTarget.position, speed);

            float distToCorral = HorizontalDistance(transform.position, corralTarget.position);
            float throwTrigger = heldSheep.Model.Type == SheepType.Explosive
                ? Mathf.Min(config.ThrowTriggerDistance, OwnExplosiveDropDistance)
                : config.ThrowTriggerDistance;
            if (distToCorral <= throwTrigger && HasClearThrowPath(corralTarget, distToCorral))
                ThrowHeldSheepToward(corralTarget, pacing.ReactionPauseSeconds, distToCorral, "¡Allá va!");
        }

        private void TickEjectGoat(BotPacing pacing)
        {
            goatCarryTimer += Time.fixedDeltaTime;
            Vector3 ejectTarget = humanCorralTarget != null ? humanCorralTarget.position : Vector3.zero;
            Vector3 toTarget = ejectTarget - transform.position;
            toTarget.y = 0f;
            Vector3 throwDir = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : transform.forward;
            float speed = config.BaseMoveSpeed * pacing.SpeedMultiplier * eventSpeedMultiplier;

            if (carryIntent == CarryIntent.SabotageOpponent && humanCorralTarget != null && goatCarryTimer < MaxGoatCarrySeconds)
            {
                MoveTowardsTarget(humanCorralTarget.position, speed);
                float distToHuman = HorizontalDistance(transform.position, humanCorralTarget.position);
                if (distToHuman <= config.ThrowTriggerDistance && HasClearThrowPath(humanCorralTarget, distToHuman))
                    ThrowHeldGoat(throwDir, pacing.ReactionPauseSeconds);
                return;
            }

            MoveTowardsTarget(transform.position + throwDir * 4f, speed);

            bool playerAhead = HasNearbyBlocker(throwDir, 2.8f, PlayerLayerBit);
            bool wallTooClose = HasNearbyBlocker(throwDir, 1.35f, config.ObstacleMask);
            if (!playerAhead && !wallTooClose)
                ThrowHeldGoat(throwDir, pacing.ReactionPauseSeconds);
        }

        private bool HasClearThrowPath(Transform target, float horizontalDist)
        {
            Vector3 origin = transform.position + Vector3.up * 1.25f;
            Vector3 aimPoint = target.position + Vector3.up * 1.45f;
            Vector3 toTarget = aimPoint - origin;
            float dist = toTarget.magnitude;
            if (dist <= 0.1f)
                return true;

            int mask = config.ObstacleMask | PlayerLayerBit;
            int hitCount = Physics.SphereCastNonAlloc(origin, 0.52f, toTarget / dist, throwCastBuffer, dist, mask, QueryTriggerInteraction.Ignore);
            float closestDist = float.MaxValue;
            Collider closestCollider = null;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = throwCastBuffer[i];
                if (IsIgnoredThrowCollider(hit.transform, target))
                    continue;

                if (hit.distance < closestDist)
                {
                    closestDist = hit.distance;
                    closestCollider = hit.collider;
                }
            }

            if (closestCollider == null)
                return true;

            if (closestCollider.gameObject.layer == 8 && closestDist <= 3.5f)
                return false;

            if (closestDist <= 2.2f)
                return false;

            return horizontalDist <= 4.8f || closestDist >= dist - 1.5f;
        }

        private bool HasNearbyBlocker(Vector3 dir, float range, int mask)
        {
            Vector3 origin = transform.position + Vector3.up * 1.2f;
            int hitCount = Physics.SphereCastNonAlloc(origin, 0.48f, dir, throwCastBuffer, range, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hitCount; i++)
            {
                if (!IsIgnoredThrowCollider(throwCastBuffer[i].transform, humanCorralTarget))
                    return true;
            }
            return false;
        }

        private bool IsIgnoredThrowCollider(Transform hitTransform, Transform goalTarget)
        {
            if (hitTransform == null || hitTransform.IsChildOf(transform))
                return true;
            if (heldSheep != null && hitTransform.IsChildOf(heldSheep.transform))
                return true;
            return goalTarget != null && goalTarget.parent != null && hitTransform.IsChildOf(goalTarget.parent);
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

            float distToTarget = HorizontalDistance(transform.position, rageTarget.position);
            float maxDuration = Mathf.Min(config.MaxRageSeconds, MaxEffectiveRageSeconds);
            if (maxDuration - stateTimer >= RageAbandonElapsedSeconds && distToTarget > RageAbandonDistance)
            {
                Say("¡Paso, a por ovejas!");
                FinishRage();
                return;
            }

            if (equippedWeapon == null)
                TryGrabNearbyWeapon();

            float speed = config.BaseMoveSpeed * Mathf.Max(1.05f, pacing.SpeedMultiplier * 1.12f) * eventSpeedMultiplier;
            MoveTowardsTarget(rageTarget.position, speed);

            if (distToTarget <= config.MeleeAttackRange)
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

        private void TriggerRage(bool allowDuo = true)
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
            stateTimer = Mathf.Min(config.MaxRageSeconds, MaxEffectiveRageSeconds);
            Say("¡A por este!");

            if (allowDuo && allyBot != null && Random.value < config.DuoRageChance)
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
            bool canGrabDelivered = sheep.Model.IsDelivered &&
                                    (IsGoatObject(sheep) || (sheep.AllowStealing && sheep.DeliveredOwnerIndex == 0));

            if (targetBody == null || targetBody.isKinematic || sheep.IsHeld || (sheep.Model.IsDelivered && !canGrabDelivered))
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

            bool wasStolen = heldSheep.Model.IsDelivered;
            heldSheep.OnEscapeRequested += HandleSheepEscape;
            heldSheep.NotifyGrabbed();
            bool grabbedGoat = IsGoatObject(heldSheep);
            goatCarryTimer = 0f;
            if (grabbedGoat && carryIntent != CarryIntent.SabotageOpponent)
                carryIntent = CarryIntent.EjectGoat;
            if (wasStolen && !grabbedGoat)
                revengeStealWindowTimer = 0f;

            pauseTimer = grabbedGoat
                ? config.MinMicroPause * 0.2f
                : Random.Range(config.MinMicroPause, config.MaxMicroPause) * 0.55f;
            EnterState(BotState.CarryToCorral);
            if (grabbedGoat)
                Say(carryIntent == CarryIntent.SabotageOpponent ? "¡Pa tu corral!" : "¡Fuera bicho!");
            else if (carryIntent == CarryIntent.SabotageOpponent)
                Say("¡Toma bomba!");
            else
                Say("¡Mía!");
        }

        private void ThrowHeldGoat(Vector3 dir, float reactionPauseSeconds)
        {
            Rigidbody bodyToThrow = heldBody;
            SheepObject thrownGoat = heldSheep;
            float noise = config.AimNoiseDegrees * 0.5f;
            Vector3 aimedDir = Quaternion.Euler(0f, Random.Range(-noise, noise), 0f) * dir;

            ReleaseHeldSheep(activateAbility: true);

            if (thrownGoat != null)
            {
                lastEjectedGoat = thrownGoat;
                lastEjectedGoatTimer = GoatRejectCooldownSeconds;
            }

            if (bodyToThrow != null)
            {
                bodyToThrow.linearVelocity = Vector3.zero;
                bodyToThrow.angularVelocity = Vector3.zero;
                Vector3 impulse = aimedDir * (config.ThrowForce * 1.15f) + Vector3.up * (config.UpwardThrowForce * 1.1f);
                bodyToThrow.AddForce(impulse, ForceMode.Impulse);
            }

            pauseTimer = reactionPauseSeconds * 0.45f;
            EnterState(BotState.SearchSheep);
            Say(humanCorralTarget != null ? "¡Devuelta!" : "¡Fuera!");
        }

        private void ThrowHeldSheepToward(
            Transform destination,
            float reactionPauseSeconds,
            float distanceToCorral,
            string phrase,
            float upwardBoost = 1f)
        {
            Rigidbody bodyToThrow = heldBody;
            Vector3 toCorral = destination != null
                ? destination.position - transform.position
                : transform.forward;
            toCorral.y = 0f;

            Vector3 dir = toCorral.sqrMagnitude > 0.001f ? toCorral.normalized : transform.forward;
            float noise = config.AimNoiseDegrees * (isInvertedEventActive ? 2.6f : 1f);
            dir = Quaternion.Euler(0f, Random.Range(-noise, noise), 0f) * dir;

            ReleaseHeldSheep(activateAbility: true);

            if (bodyToThrow != null)
            {
                bodyToThrow.linearVelocity = Vector3.zero;
                bodyToThrow.angularVelocity = Vector3.zero;
                Vector3 impulse = ComputeBallisticThrowImpulse(bodyToThrow, destination, dir, upwardBoost);
                bodyToThrow.AddForce(impulse, ForceMode.Impulse);
            }

            pauseTimer = reactionPauseSeconds + Random.Range(0f, config.MinMicroPause);
            EnterState(BotState.SearchSheep);
            Say(phrase);
        }

        private Vector3 ComputeBallisticThrowImpulse(Rigidbody body, Transform destination, Vector3 aimDir, float upwardBoost)
        {
            float mass = Mathf.Max(0.1f, body.mass);
            float upImpulse = config.UpwardThrowForce * upwardBoost;
            if (destination == null)
                return aimDir * config.ThrowForce + Vector3.up * upImpulse;

            Vector3 flatToDest = destination.position - body.position;
            flatToDest.y = 0f;
            float horizontalDist = flatToDest.magnitude;

            float g = Mathf.Max(0.5f, Mathf.Abs(Physics.gravity.y));
            float vy = upImpulse / mass;
            float dropHeight = Mathf.Max(0f, body.position.y - (destination.position.y + 0.4f));
            float flightTime = (vy + Mathf.Sqrt(vy * vy + 2f * g * dropHeight)) / g;

            float neededForwardImpulse = (horizontalDist / Mathf.Max(0.2f, flightTime)) * mass;
            float clampedForward = Mathf.Clamp(neededForwardImpulse, 1.5f, config.ThrowForce * 1.4f);
            return aimDir * clampedForward + Vector3.up * upImpulse;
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
            carryIntent = CarryIntent.DeliverOwn;
            goatCarryTimer = 0f;

            if (released != null)
            {
                released.OnEscapeRequested -= HandleSheepEscape;
                if (released.gameObject.activeInHierarchy && released.gameObject.scene.isLoaded)
                    released.NotifyReleased(false, activateAbility, 1);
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

        private SheepObject FindBestSheep() => FindBestSheep(out _);

        private SheepObject FindBestSheep(out float bestScore)
        {
            IReadOnlyList<SheepMovement> all = SheepMovement.Active;
            SheepObject best = null;
            bestScore = float.MaxValue;
            SheepObject allyReserved = allyBot != null ? allyBot.ReservedSheep : null;
            bool allyAlreadyRaiding = allyBot != null && allyBot.IsTargetingOpponentCorral;
            float stealScoreOffset = ComputeStealScoreOffset();

            for (int i = 0; i < all.Count; i++)
            {
                SheepMovement m = all[i];
                if (m == null || m.IsGoat || m.SheepObject == null)
                    continue;

                if (!TryScoreCandidate(m.SheepObject, allyReserved, allyAlreadyRaiding, stealScoreOffset, out float score))
                    continue;

                if (score < bestScore)
                {
                    bestScore = score;
                    best = m.SheepObject;
                }
            }

            return best;
        }

        private void TrySwitchToBetterSheep()
        {
            SheepObject best = FindBestSheep(out float bestScore);
            if (best == null || best == targetSheep)
                return;

            SheepObject allyReserved = allyBot != null ? allyBot.ReservedSheep : null;
            bool allyAlreadyRaiding = allyBot != null && allyBot.IsTargetingOpponentCorral;
            float stealScoreOffset = ComputeStealScoreOffset();

            if (!TryScoreCandidate(targetSheep, allyReserved, allyAlreadyRaiding, stealScoreOffset, out float currentScore)
                || bestScore + RetargetHysteresisMeters < currentScore)
            {
                targetSheep = best;
            }
        }

        private bool TryScoreCandidate(
            SheepObject candidate,
            SheepObject allyReserved,
            bool allyAlreadyRaiding,
            float stealScoreOffset,
            out float score)
        {
            score = float.MaxValue;
            bool isFreeTarget = IsValidTargetSheep(candidate);
            bool isStealTarget = !isFreeTarget && !allyAlreadyRaiding && IsStealableHumanSheep(candidate);
            if (!isFreeTarget && !isStealTarget)
                return false;

            float dist = HorizontalDistance(transform.position, candidate.transform.position);
            bool isRelayNearby = !isStealTarget && dist <= config.GroundRelayRadius &&
                                 (allyBot == null || HorizontalDistance(allyBot.transform.position, candidate.transform.position) > dist + 1.2f);

            if (candidate == allyReserved && !isRelayNearby)
                return false;

            float stealOffset = isStealTarget ? stealScoreOffset : 0f;
            score = BotTargetScorer.Score(dist, candidate.Model.BasePoints, isRelayNearby, stealOffset);
            return true;
        }

        private float ComputeStealScoreOffset()
        {
            if (revengeStealWindowTimer > 0f)
                return RevengeStealDistancePenalty;

            int humanScore = humanDeliverOp != null ? humanDeliverOp.CurrentScore.TotalScore : 0;
            int botScore = botDeliverOp != null ? botDeliverOp.CurrentScore.TotalScore : 0;
            return botScore < humanScore ? BehindStealDistancePenalty : NormalStealDistancePenalty;
        }

        private bool IsStealableHumanSheep(SheepObject candidate)
        {
            return candidate != null
                   && candidate.gameObject.activeInHierarchy
                   && !candidate.IsHeld
                   && candidate.Model.IsDelivered
                   && candidate.AllowStealing
                   && candidate.DeliveredOwnerIndex == 0
                   && candidate.transform.position.y - transform.position.y <= config.MaxHeightReachDifference;
        }

        private bool IsValidAnimalTarget(SheepObject candidate)
        {
            if (candidate == null || !candidate.gameObject.activeInHierarchy || candidate.IsHeld)
                return false;

            if (IsGoatObject(candidate))
                return (IsGoatInOwnCorral(candidate) || (candidate == targetSheep && carryIntent == CarryIntent.SabotageOpponent))
                       && !ShouldYieldGoatToAlly(candidate);

            if (candidate.Model.IsDelivered)
                return candidate == targetSheep && candidate.AllowStealing && candidate.DeliveredOwnerIndex == 0;

            if (candidate == targetSheep && carryIntent == CarryIntent.SabotageOpponent && candidate.Model.Type == SheepType.Explosive)
                return true;

            return IsValidTargetSheep(candidate);
        }

        private bool IsFinalStretch()
            => roundTimerOp != null && roundTimerOp.State.RemainingSeconds <= FinalStretchSeconds;

        private SheepObject TryPickTrollTarget()
        {
            if (trollCooldownTimer > 0f || humanCorralTarget == null)
                return null;

            if (allyBot != null && allyBot.IsSabotagingOpponent)
            {
                trollCooldownTimer = TrollRetryCooldownSeconds;
                return null;
            }

            int scoreDelta = GetScoreDelta();
            if (scoreDelta <= -DesperateDeficitThreshold)
            {
                int humanDelivered = humanDeliverOp != null ? humanDeliverOp.CurrentScore.DeliveredCount : 0;
                int botScore = botDeliverOp != null ? botDeliverOp.CurrentScore.TotalScore : 0;
                if (explosiveSabotageAttempts >= MaxExplosiveSabotageAttemptsPerRound || botScore <= 0 || humanDelivered < 3)
                {
                    trollCooldownTimer = TrollRetryCooldownSeconds;
                    return null;
                }
                return TryPickSabotageWithProfile(DesperateExplosiveChance, DesperateTrollCooldownSeconds, false, true, TrollMaxSearchRange);
            }

            if (IsFinalStretch())
            {
                trollCooldownTimer = TrollRetryCooldownSeconds;
                return null;
            }

            if (scoreDelta >= WinningLeadThreshold)
                return TryPickSabotageWithProfile(WinningGoatTrollChance, TrollPlayCooldownSeconds, true, false, TrollMaxSearchRange);

            if (scoreDelta >= 0)
                return TryPickSabotageWithProfile(OccasionalGoatTrollChance, OccasionalTrollCooldownSeconds, true, false, OccasionalGoatSearchRange);

            trollCooldownTimer = TrollRetryCooldownSeconds;
            return null;
        }

        private SheepObject TryPickSabotageWithProfile(
            float chance,
            float successCooldown,
            bool allowGoat,
            bool allowExplosive,
            float maxRange)
        {
            if (Random.value >= chance)
            {
                trollCooldownTimer = TrollRetryCooldownSeconds;
                return null;
            }

            SheepObject sabotageTarget = FindSabotageTarget(allowGoat, allowExplosive, maxRange);
            if (sabotageTarget == null)
            {
                trollCooldownTimer = TrollRetryCooldownSeconds;
                return null;
            }

            trollCooldownTimer = successCooldown;
            carryIntent = CarryIntent.SabotageOpponent;
            bool isGoat = IsGoatObject(sabotageTarget);
            if (!isGoat)
                explosiveSabotageAttempts++;
            Say(isGoat ? "¡Regalito!" : "¡Toma bomba!");
            return sabotageTarget;
        }

        private int GetScoreDelta()
        {
            int humanScore = humanDeliverOp != null ? humanDeliverOp.CurrentScore.TotalScore : 0;
            int botScore = botDeliverOp != null ? botDeliverOp.CurrentScore.TotalScore : 0;
            return botScore - humanScore;
        }

        private SheepObject FindSabotageTarget(bool allowGoat, bool allowExplosive, float maxRange)
        {
            IReadOnlyList<SheepMovement> all = SheepMovement.Active;
            SheepObject best = null;
            float bestDist = maxRange;
            SheepObject allyReserved = allyBot != null ? allyBot.ReservedSheep : null;

            for (int i = 0; i < all.Count; i++)
            {
                SheepMovement m = all[i];
                if (m == null || m.SheepObject == null)
                    continue;

                SheepObject candidate = m.SheepObject;
                bool isGoat = m.IsGoat;
                bool isExplosive = !isGoat && candidate.Model.Type == SheepType.Explosive;
                if ((isGoat && !allowGoat) || (isExplosive && !allowExplosive) || (!isGoat && !isExplosive))
                    continue;

                if (candidate.IsHeld || candidate.Model.IsDelivered || candidate == allyReserved)
                    continue;
                if (isGoat && ((candidate == lastEjectedGoat && lastEjectedGoatTimer > 0f) || ShouldYieldGoatToAlly(candidate)))
                    continue;
                if (candidate.transform.position.y - transform.position.y > config.MaxHeightReachDifference)
                    continue;

                float dist = HorizontalDistance(transform.position, candidate.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = candidate;
                }
            }
            return best;
        }

        private SheepObject FindThreatGoatInOwnCorral()
        {
            if (corralTarget == null)
                return null;

            if (allyBot != null && allyBot.IsHandlingGoat)
                return null;

            IReadOnlyList<SheepMovement> all = SheepMovement.Active;
            SheepObject best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < all.Count; i++)
            {
                SheepMovement m = all[i];
                if (m == null || !m.IsGoat || m.SheepObject == null)
                    continue;

                SheepObject candidate = m.SheepObject;
                if (candidate.IsHeld || (candidate == lastEjectedGoat && lastEjectedGoatTimer > 0f))
                    continue;

                if (!IsGoatInOwnCorral(candidate) || ShouldYieldGoatToAlly(candidate))
                    continue;

                float dist = HorizontalDistance(transform.position, candidate.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = candidate;
                }
            }

            return best;
        }

        private bool IsGoatInOwnCorral(SheepObject goat)
        {
            if (goat == null || !goat.gameObject.activeInHierarchy || corralTarget == null)
                return false;

            if (goat.Model.IsDelivered && goat.DeliveredOwnerIndex == 1)
                return true;

            return HorizontalDistance(goat.transform.position, corralTarget.position) <= BotCorralGoatRadius;
        }

        private bool ShouldYieldGoatToAlly(SheepObject goat)
        {
            if (allyBot == null || !allyBot.gameObject.activeInHierarchy)
                return false;

            if (allyBot.ReservedSheep == goat || allyBot.IsHandlingGoat)
                return true;

            if (allyBot.state != BotState.SearchSheep)
                return false;

            float myDist = HorizontalDistance(transform.position, goat.transform.position);
            float allyDist = HorizontalDistance(allyBot.transform.position, goat.transform.position);
            return allyDist + 0.5f < myDist;
        }

        private static bool IsGoatObject(SheepObject candidate)
        {
            if (candidate == null)
                return false;

            SheepMovement move = candidate.GetComponent<SheepMovement>();
            return move != null && move.IsGoat;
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
                TryHopLowCorralFence(desired);
            }

            HandleStuckRecovery(desired);
        }

        private void TryHopLowCorralFence(Vector3 desiredDir)
        {
            if (!isGrounded || fenceHopCooldownTimer > 0f)
                return;

            int fenceMask = config.ObstacleMask & ~(1 << 3);
            Vector3 lowOrigin = transform.position + desiredDir * 0.55f + Vector3.up * LowFenceRayHeight;
            Vector3 highOrigin = transform.position + desiredDir * 0.55f + Vector3.up * AvoidRayHeight;
            bool hitsLow = Physics.Raycast(lowOrigin, desiredDir, LowFenceHopDistance, fenceMask, QueryTriggerInteraction.Ignore);
            bool hitsHigh = Physics.Raycast(highOrigin, desiredDir, LowFenceHopDistance, fenceMask, QueryTriggerInteraction.Ignore);
            if (!hitsLow || hitsHigh)
                return;

            fenceHopCooldownTimer = LowFenceHopCooldownSeconds;
            rb.AddForce(Vector3.up * config.JumpImpulse, ForceMode.VelocityChange);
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

            dir = ApplyAllySeparation(dir);
            int avoidMask = state == BotState.Enraged ? config.ObstacleMask : (config.ObstacleMask | PlayerLayerBit);
            Vector3 rayOrigin = transform.position + dir * 0.55f + Vector3.up * AvoidRayHeight;
            float rayRange = Mathf.Max(0.4f, config.ObstacleAvoidDistance - 0.55f);

            if (!Physics.Raycast(rayOrigin, dir, rayRange, avoidMask, QueryTriggerInteraction.Ignore))
                return dir;

            Vector3 rightDir = Quaternion.Euler(0f, AvoidAngleDegrees, 0f) * dir;
            if (!Physics.Raycast(transform.position + rightDir * 0.55f + Vector3.up * AvoidRayHeight, rightDir, rayRange, avoidMask, QueryTriggerInteraction.Ignore))
                return rightDir;

            Vector3 leftDir = Quaternion.Euler(0f, -AvoidAngleDegrees, 0f) * dir;
            if (!Physics.Raycast(transform.position + leftDir * 0.55f + Vector3.up * AvoidRayHeight, leftDir, rayRange, avoidMask, QueryTriggerInteraction.Ignore))
                return leftDir;

            return Vector3.Cross(Vector3.up, dir).normalized;
        }

        private Vector3 ApplyAllySeparation(Vector3 desiredDir)
        {
            if (state == BotState.Enraged || allyBot == null || !allyBot.gameObject.activeInHierarchy)
                return desiredDir;

            Vector3 away = transform.position - allyBot.transform.position;
            away.y = 0f;
            float dist = away.magnitude;
            if (dist <= 0.001f || dist >= AllySeparationRadius)
                return desiredDir;

            float strength = (1f - dist / AllySeparationRadius) * AllySeparationWeight;
            Vector3 blended = desiredDir + away.normalized * strength;
            return blended.sqrMagnitude > 0.001f ? blended.normalized : desiredDir;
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
                holdPoint = CreateChildPoint("HoldPoint", new Vector3(0f, 0.55f, 1.25f));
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
