using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Config;
using UnityEngine;
using SheepModel = SheepYeet.Architecture.Model.Sheep;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SheepObject : MonoBehaviour
    {
        [SerializeField] private SO_SheepConfig config;
        [SerializeField] private TrailRenderer throwTrail;
        [SerializeField] private bool showTypeLabel = true;

        private Rigidbody rb;
        private ISheepAbility ability;
        private SheepAudio sheepAudio;

        public SheepModel Model { get; private set; }
        public event Action OnEscapeRequested;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            ability = GetComponent<ISheepAbility>();
            sheepAudio = GetComponent<SheepAudio>();
            if (throwTrail == null)
                throwTrail = GetComponentInChildren<TrailRenderer>();
            ConfigureThrowTrail();

            if (config != null)
            {
                rb.mass = config.Mass;
                Model = new SheepModel(GetInstanceID(), config.Type, config.BasePoints);
            }
            else
            {
                Model = new SheepModel(GetInstanceID(), SheepType.Normal, 100);
            }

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

        public void NotifyGrabbed()
        {
            sheepAudio?.PlayBleat();
        }

        public void RequestEscape()
        {
            OnEscapeRequested?.Invoke();
        }

        public void NotifyReleased()
        {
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
