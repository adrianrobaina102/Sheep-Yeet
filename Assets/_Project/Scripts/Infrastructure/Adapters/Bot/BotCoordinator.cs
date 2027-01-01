using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Infrastructure.Adapters.Corral;
using SheepYeet.Infrastructure.Adapters.Events;
using SheepYeet.Infrastructure.Adapters.Sheep;
using SheepYeet.Infrastructure.Composition;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Bot
{
    public sealed class BotCoordinator : MonoBehaviour
    {
        private const float TheftResetWindowSeconds = 12f;

        [Header("Bots Setup")]
        [SerializeField] private BotFarmerAI botPrefab;
        [SerializeField] private SO_BotConfig botConfig;
        [SerializeField] private RandomEventManager randomEventManager;

        private readonly List<BotFarmerAI> spawnedBots = new List<BotFarmerAI>();
        private CorralGroup subscribedCorralGroup;
        private Transform botCorralTransform;
        private DeliverSheepOperation botDeliverOp;
        private int consecutiveThefts;
        private float lastTheftTime = -100f;

        public bool CanSpawnBots => botConfig != null;

        private void OnEnable()
        {
            if (randomEventManager != null)
                randomEventManager.OnEventActiveChanged += HandleEventActiveChanged;
            if (subscribedCorralGroup != null)
            {
                subscribedCorralGroup.OnBotCorralSheepRemoved -= HandleBotCorralSheepRemoved;
                subscribedCorralGroup.OnBotCorralSheepRemoved += HandleBotCorralSheepRemoved;
            }
        }

        private void OnDisable()
        {
            if (randomEventManager != null)
                randomEventManager.OnEventActiveChanged -= HandleEventActiveChanged;
            if (subscribedCorralGroup != null)
                subscribedCorralGroup.OnBotCorralSheepRemoved -= HandleBotCorralSheepRemoved;
        }

        public bool InitializeAndSpawn(
            MatchMode matchMode,
            CorralGroup corralGroup,
            PlayerSetup[] playerSetups,
            DeliverSheepOperation humanOp,
            DeliverSheepOperation botOp,
            RoundTimerOperation roundTimerOp = null)
        {
            if (matchMode == MatchMode.VersusSplitScreen || !CanSpawnBots || botOp == null)
                return false;

            Transform corralTarget = corralGroup != null ? corralGroup.BotCorralTarget : null;
            Transform humanCorralTarget = corralGroup != null ? corralGroup.HumanCorralTarget : null;
            BindCorralTheftEvents(corralGroup, corralTarget, botOp);
            Transform[] activeHumans = CollectActiveHumanTransforms(matchMode, playerSetups);
            int botCount = matchMode == MatchMode.CoopSplitScreen ? 2 : 1;

            for (int i = 0; i < botCount; i++)
            {
                Vector3 pos = ComputeSpawnPosition(corralTarget, i, botCount);
                Quaternion rot = ComputeInitialRotation(pos);
                BotFarmerAI bot = botPrefab != null
                    ? Instantiate(botPrefab, pos, rot)
                    : CreateRuntimeBot(pos, rot);
                bot.name = i == 0 ? "Bot_Paco" : "Bot_Pepe";
                spawnedBots.Add(bot);
            }

            for (int i = 0; i < spawnedBots.Count; i++)
            {
                BotFarmerAI ally = spawnedBots.Count > 1 ? spawnedBots[1 - i] : null;
                string displayName = i == 0 ? "BOT PACO" : "BOT PEPE";
                spawnedBots[i].Initialize(displayName, botConfig, corralTarget, activeHumans, humanOp, botOp, ally, humanCorralTarget, roundTimerOp);
            }

            return spawnedBots.Count > 0;
        }

        public void LockAll()
        {
            for (int i = 0; i < spawnedBots.Count; i++)
                spawnedBots[i]?.LockRound();
        }

        private void HandleEventActiveChanged(string eventId, bool active)
        {
            for (int i = 0; i < spawnedBots.Count; i++)
                spawnedBots[i]?.NotifyEventState(eventId, active);
        }

        private void BindCorralTheftEvents(CorralGroup corralGroup, Transform corralTarget, DeliverSheepOperation botOp)
        {
            if (subscribedCorralGroup != null)
                subscribedCorralGroup.OnBotCorralSheepRemoved -= HandleBotCorralSheepRemoved;

            subscribedCorralGroup = corralGroup;
            botCorralTransform = corralTarget;
            botDeliverOp = botOp;
            consecutiveThefts = 0;
            lastTheftTime = -100f;

            if (subscribedCorralGroup != null && isActiveAndEnabled)
                subscribedCorralGroup.OnBotCorralSheepRemoved += HandleBotCorralSheepRemoved;
        }

        private void HandleBotCorralSheepRemoved(SheepObject stolenSheep)
        {
            if (stolenSheep == null || spawnedBots.Count == 0)
                return;

            consecutiveThefts = Time.time - lastTheftTime <= TheftResetWindowSeconds ? consecutiveThefts + 1 : 1;
            lastTheftTime = Time.time;

            int remainingCount = botDeliverOp != null ? botDeliverOp.CurrentScore.DeliveredCount : 1;
            bool severeTheft = consecutiveThefts >= 2 || remainingCount <= 0;
            Vector3 stealPos = botCorralTransform != null ? botCorralTransform.position : stolenSheep.transform.position;

            int defenderIndex = FindClosestBotIndex(stealPos);
            spawnedBots[defenderIndex]?.NotifyCorralTheft(stolenSheep, stealPos, severeTheft);

            if (severeTheft && spawnedBots.Count > 1)
                spawnedBots[1 - defenderIndex]?.NotifyAllyCorralRevenge();
        }

        private int FindClosestBotIndex(Vector3 referencePos)
        {
            int bestIndex = 0;
            float bestSq = float.MaxValue;
            for (int i = 0; i < spawnedBots.Count; i++)
            {
                BotFarmerAI bot = spawnedBots[i];
                if (bot == null)
                    continue;

                float sq = (bot.transform.position - referencePos).sqrMagnitude;
                if (sq < bestSq)
                {
                    bestSq = sq;
                    bestIndex = i;
                }
            }
            return bestIndex;
        }

        private static BotFarmerAI CreateRuntimeBot(Vector3 pos, Quaternion rot)
        {
            GameObject go = new GameObject("BotFarmer", typeof(CapsuleCollider), typeof(Rigidbody), typeof(BotFarmerAI));
            go.layer = 8; // Player layer
            go.transform.SetPositionAndRotation(pos, rot);
            CapsuleCollider cap = go.GetComponent<CapsuleCollider>();
            cap.radius = 0.5f;
            cap.height = 2f;
            return go.GetComponent<BotFarmerAI>();
        }

        private Vector3 ComputeSpawnPosition(Transform corralTarget, int index, int botCount)
        {
            Vector3 anchor = new Vector3(12f, 1.5f, 0f);
            Vector3 rightDir = Vector3.forward;

            if (corralTarget != null)
            {
                Vector3 toCenter = Vector3.ProjectOnPlane(-corralTarget.position, Vector3.up);
                Vector3 inward = toCenter.sqrMagnitude > 0.01f ? toCenter.normalized : Vector3.left;
                rightDir = Vector3.Cross(Vector3.up, inward).normalized;
                anchor = corralTarget.position + inward * 7.2f;
            }

            float lateral = botCount > 1 ? (index == 0 ? -2.2f : 2.2f) : 0f;
            Vector3 candidate = anchor + rightDir * lateral;

            if (Physics.Raycast(candidate + Vector3.up * 6f, Vector3.down, out RaycastHit hit, 14f, botConfig.GroundMask, QueryTriggerInteraction.Ignore))
                return hit.point + Vector3.up * 1.05f;

            return new Vector3(candidate.x, 1.15f, candidate.z);
        }

        private static Quaternion ComputeInitialRotation(Vector3 spawnPos)
        {
            Vector3 toCenter = Vector3.ProjectOnPlane(Vector3.zero - spawnPos, Vector3.up);
            return toCenter.sqrMagnitude > 0.01f
                ? Quaternion.LookRotation(toCenter.normalized, Vector3.up)
                : Quaternion.identity;
        }

        private static Transform[] CollectActiveHumanTransforms(MatchMode matchMode, PlayerSetup[] playerSetups)
        {
            if (playerSetups == null || playerSetups.Length == 0)
                return Array.Empty<Transform>();

            int count = matchMode == MatchMode.SinglePlayer ? 1 : playerSetups.Length;
            List<Transform> list = new List<Transform>(count);
            for (int i = 0; i < count; i++)
            {
                if (playerSetups[i] != null && playerSetups[i].gameObject.activeInHierarchy)
                    list.Add(playerSetups[i].transform);
            }
            return list.ToArray();
        }
    }
}
