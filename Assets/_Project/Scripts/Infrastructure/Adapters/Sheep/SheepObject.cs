using System;
using SheepYeet.Architecture.Model;
using UnityEngine;
using SheepModel = SheepYeet.Architecture.Model.Sheep;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SheepObject : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private SheepType sheepType = SheepType.Normal;
        [SerializeField, Min(0.1f)] private float mass = 1.5f;
        [SerializeField, Min(0)] private int basePoints = 100;

        [Header("Visuals")]
        [SerializeField] private TrailRenderer throwTrail;
        [SerializeField] private bool showTypeLabel = true;

        private Rigidbody rb;
        private ISheepAbility ability;
        private SheepAudio sheepAudio;

        public SheepModel Model { get; private set; }
        public bool IsHeld { get; private set; }
        public int DeliveredOwnerIndex { get; private set; } = -1;
        public bool AllowStealing { get; private set; } = true;
        public int LastActorTeamIndex { get; private set; } = -1;
        public event Action OnEscapeRequested;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.mass = mass;

            ability = GetComponent<ISheepAbility>();
            sheepAudio = GetComponent<SheepAudio>();
            if (throwTrail == null)
                throwTrail = GetComponentInChildren<TrailRenderer>();
            ConfigureThrowTrail();

            Model = new SheepModel(GetEntityId().GetHashCode(), sheepType, basePoints);

            if (showTypeLabel)
                SheepDebugLabel.Attach(gameObject, Model.Type);
        }

        public bool CanPlayerInteract(int playerIndex)
            => !Model.IsDelivered || AllowStealing;

        public void MarkDelivered(int ownerIndex = -1, bool allowStealing = false)
        {
            Model = Model.MarkDelivered();
            DeliveredOwnerIndex = ownerIndex;
            AllowStealing = allowStealing;
            ability?.OnDelivered();
            if (throwTrail != null)
                throwTrail.emitting = false;
        }

        public void UnmarkDelivered()
        {
            Model = Model.UnmarkDelivered();
            DeliveredOwnerIndex = -1;
            AllowStealing = true;
            LastActorTeamIndex = -1;
            ability?.OnUndelivered();
        }

        public void ClearLastActorTeam() => LastActorTeamIndex = -1;

        public void NotifyGrabbed()
        {
            IsHeld = true;
            ability?.OnGrabbed();
            sheepAudio?.PlayBleat();
        }

        public void RequestEscape()
        {
            OnEscapeRequested?.Invoke();
        }

        public void NotifyReleased(bool isMeleeHit = false, bool activateAbility = true, int actorTeamIndex = -1)
        {
            IsHeld = false;
            if (actorTeamIndex >= 0)
                LastActorTeamIndex = actorTeamIndex;

            if (throwTrail != null && !Model.IsDelivered)
            {
                throwTrail.Clear();
                throwTrail.emitting = true;
            }
            if (isMeleeHit)
                sheepAudio?.PlayHitBleat();
            else
                sheepAudio?.PlayBleat();

            if (activateAbility)
                ability?.OnReleased();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (throwTrail != null && throwTrail.emitting)
                throwTrail.emitting = false;
        }

        private void ConfigureThrowTrail()
        {
            if (throwTrail == null)
                return;

            throwTrail.emitting = false;

            SkinnedMeshRenderer sheepRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
            if (sheepRenderer == null || sheepRenderer.sharedMaterial == null)
                return;

            Material mat = sheepRenderer.sharedMaterial;
            Color trailColor = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;
            throwTrail.startColor = trailColor;
            throwTrail.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0f);
        }
    }
}
