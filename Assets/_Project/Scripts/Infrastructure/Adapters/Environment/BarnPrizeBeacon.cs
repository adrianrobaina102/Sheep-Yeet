using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    public sealed class BarnPrizeBeacon : MonoBehaviour
    {
        [SerializeField] private Color beaconColor = new Color(1f, 0.85f, 0.35f, 0.65f);
        [SerializeField] private float lightRange = 6f;
        [SerializeField] private float baseIntensity = 2.2f;
        [SerializeField] private float pulseSpeed = 2.2f;

        private Light glowLight;
        private Material sparkleMaterial;
        private Texture2D softCircleTex;

        private void Awake()
        {
            CreateGlowLight();
            CreateSparkleEmitter();
        }

        private void Update()
        {
            if (glowLight != null)
                glowLight.intensity = baseIntensity + Mathf.Sin(Time.time * pulseSpeed) * 0.45f;
        }

        private void CreateGlowLight()
        {
            GameObject lightGo = new GameObject("PrizeBeaconLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 0.8f, 0f);

            glowLight = lightGo.AddComponent<Light>();
            glowLight.type = LightType.Point;
            glowLight.color = beaconColor;
            glowLight.range = lightRange;
            glowLight.intensity = baseIntensity;
        }

        private void CreateSparkleEmitter()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
                return;

            softCircleTex = SoftParticleTextureUtility.CreateSoftCircle(32, 2.5f);
            sparkleMaterial = new Material(shader) { mainTexture = softCircleTex };

            GameObject psGo = new GameObject("PrizeBeaconSparkles");
            psGo.transform.SetParent(transform, false);

            ParticleSystem ps = psGo.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.45f, 0.95f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.08f);
            main.startColor = beaconColor;
            main.maxParticles = 24;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 8f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.75f;
            psGo.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            if (psGo.TryGetComponent(out ParticleSystemRenderer renderer))
                renderer.sharedMaterial = sparkleMaterial;
        }

        private void OnDestroy()
        {
            if (sparkleMaterial != null) Destroy(sparkleMaterial);
            if (softCircleTex != null) Destroy(softCircleTex);
        }
    }
}
