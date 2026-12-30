using SheepYeet.Architecture.Domain;
using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Adapters.Corral;
using SheepYeet.Infrastructure.Adapters.Sheep;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class ThrowTrajectoryPreview : MonoBehaviour
    {
        private const int MaxSamples = 55;
        private const float StepSeconds = 0.06f;
        private const float LineWidth = 0.12f;
        private const float RingRadius = 1.15f;
        private const float InnerRingRadius = 0.45f;
        private const int RingSegments = 24;
        private const float RingYOffset = 0.08f;
        private const float PulseSpeed = 7f;
        private const float PulseAmplitude = 0.08f;
        private const float CorralCheckRadius = 0.4f;

        [SerializeField] private LayerMask collisionMask = ~0;

        private readonly Vector3[] arcBuffer = new Vector3[MaxSamples];
        private readonly Collider[] corralBuffer = new Collider[4];
        private LineRenderer arcLine;
        private LineRenderer ringLine;
        private LineRenderer innerRingLine;
        private Material lineMaterial;

        private static readonly Color StandardColor = new Color(0.25f, 0.95f, 0.45f, 0.9f);
        private static readonly Color BalloonColor = new Color(0.35f, 0.85f, 1f, 0.92f);
        private static readonly Color CorralHitColor = new Color(1f, 0.85f, 0.15f, 0.98f);

        private void Awake()
        {
            CreateRenderers();
            Hide();
        }

        private void OnDestroy()
        {
            if (lineMaterial != null)
                Destroy(lineMaterial);
        }

        public void Show(
            Vector3 origin,
            Vector3 forward,
            float forwardForce,
            float upwardForce,
            float mass,
            BalloonSheep balloon,
            LayerMask ignoreLayers)
        {
            EnsureRenderers();

            float lift = balloon != null ? balloon.FloatAcceleration : 0f;
            float maxRise = balloon != null ? balloon.MaxRiseSpeed : float.MaxValue;
            float liftDuration = balloon != null ? balloon.PreviewFloatDuration : 0f;

            TrajectoryPoint velocity = ThrowTrajectoryCalculator.ComputeInitialVelocity(
                new TrajectoryPoint(forward.x, forward.y, forward.z),
                forwardForce,
                upwardForce,
                mass);

            TrajectoryPoint[] samples = ThrowTrajectoryCalculator.SamplePoints(
                new TrajectoryPoint(origin.x, origin.y, origin.z),
                velocity,
                Physics.gravity.y,
                lift,
                maxRise,
                liftDuration,
                StepSeconds,
                MaxSamples);

            int rayMask = collisionMask.value & ~ignoreLayers.value;
            int pointCount = BuildTruncatedArc(samples, rayMask, out Vector3 landingPoint, out bool hasLanding);

            Color tint = ResolveTint(balloon != null, hasLanding, landingPoint);
            ApplyArc(pointCount, tint);
            ApplyLandingTarget(hasLanding, landingPoint, tint);
        }

        public void Hide()
        {
            if (arcLine != null)
                arcLine.enabled = false;
            if (ringLine != null)
                ringLine.enabled = false;
            if (innerRingLine != null)
                innerRingLine.enabled = false;
        }

        private Color ResolveTint(bool isBalloon, bool hasLanding, Vector3 landingPoint)
        {
            if (hasLanding && IsInsideCorral(landingPoint))
                return CorralHitColor;

            return isBalloon ? BalloonColor : StandardColor;
        }

        private bool IsInsideCorral(Vector3 point)
        {
            int hits = Physics.OverlapSphereNonAlloc(point, CorralCheckRadius, corralBuffer, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits; i++)
            {
                if (corralBuffer[i] != null && corralBuffer[i].GetComponentInParent<CorralZone>() != null)
                    return true;
            }
            return false;
        }

        private int BuildTruncatedArc(
            TrajectoryPoint[] samples,
            int rayMask,
            out Vector3 landingPoint,
            out bool hasLanding)
        {
            landingPoint = Vector3.zero;
            hasLanding = false;
            if (samples.Length == 0)
                return 0;

            arcBuffer[0] = ToVector3(samples[0]);
            for (int i = 1; i < samples.Length; i++)
            {
                Vector3 prev = arcBuffer[i - 1];
                Vector3 next = ToVector3(samples[i]);
                Vector3 delta = next - prev;
                float dist = delta.magnitude;

                if (dist > 0.001f && Physics.Raycast(prev, delta / dist, out RaycastHit hit, dist, rayMask, QueryTriggerInteraction.Ignore))
                {
                    arcBuffer[i] = hit.point;
                    landingPoint = hit.point + hit.normal * RingYOffset;
                    hasLanding = true;
                    return i + 1;
                }

                arcBuffer[i] = next;
            }

            return samples.Length;
        }

        private void ApplyArc(int count, Color color)
        {
            arcLine.enabled = count >= 2;
            if (!arcLine.enabled)
                return;

            arcLine.startColor = color;
            arcLine.endColor = new Color(color.r, color.g, color.b, 0.2f);
            arcLine.positionCount = count;
            for (int i = 0; i < count; i++)
                arcLine.SetPosition(i, arcBuffer[i]);
        }

        private void ApplyLandingTarget(bool visible, Vector3 center, Color color)
        {
            float pulse = 1f + Mathf.Sin(Time.time * PulseSpeed) * PulseAmplitude;
            UpdateCircle(ringLine, visible, center, RingRadius * pulse, color);
            UpdateCircle(innerRingLine, visible, center, InnerRingRadius, color);
        }

        private static void UpdateCircle(LineRenderer line, bool visible, Vector3 center, float radius, Color color)
        {
            if (line == null)
                return;

            line.enabled = visible;
            if (!visible)
                return;

            line.startColor = color;
            line.endColor = color;
            for (int i = 0; i < RingSegments; i++)
            {
                float angle = (i / (float)RingSegments) * Mathf.PI * 2f;
                Vector3 pos = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                line.SetPosition(i, pos);
            }
        }

        private void EnsureRenderers()
        {
            if (arcLine == null || ringLine == null || innerRingLine == null)
                CreateRenderers();
        }

        private void CreateRenderers()
        {
            if (lineMaterial == null)
            {
                Shader shader = Shader.Find("Sprites/Default");
                if (shader == null)
                    shader = Shader.Find("Universal Render Pipeline/Unlit");
                lineMaterial = new Material(shader);
            }

            if (arcLine == null)
                arcLine = CreateChildLine("ThrowArcPreview", false, MaxSamples);
            if (ringLine == null)
                ringLine = CreateChildLine("ThrowLandingRing", true, RingSegments);
            if (innerRingLine == null)
                innerRingLine = CreateChildLine("ThrowInnerRing", true, RingSegments);
        }

        private LineRenderer CreateChildLine(string childName, bool loop, int count)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            LineRenderer line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.loop = loop;
            line.positionCount = count;
            line.startWidth = LineWidth;
            line.endWidth = loop ? LineWidth : LineWidth * 0.6f;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.sharedMaterial = lineMaterial;
            line.enabled = false;
            return line;
        }

        private static Vector3 ToVector3(TrajectoryPoint p) => new Vector3(p.X, p.Y, p.Z);
    }
}
