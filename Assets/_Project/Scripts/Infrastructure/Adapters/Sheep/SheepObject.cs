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

        public void MarkDelivered()
        {
            Model = Model.MarkDelivered();
            ability?.OnDelivered();
            if (throwTrail != null)
                throwTrail.emitting = false;
        }

        public void UnmarkDelivered()
        {
            Model = Model.UnmarkDelivered();
            ability?.OnUndelivered();
        }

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

        public void NotifyReleased()
        {
            IsHeld = false;
            if (Model.IsDelivered)
                return;

            if (throwTrail != null)
            {
                throwTrail.Clear();
                throwTrail.emitting = true;
            }
            sheepAudio?.PlayBleat();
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
