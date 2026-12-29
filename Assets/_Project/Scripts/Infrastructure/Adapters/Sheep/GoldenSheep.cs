using SheepYeet.Infrastructure.Adapters.Environment;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    public sealed class GoldenSheep : MonoBehaviour, ISheepAbility
    {
        [SerializeField] private Color auraColor = new Color(1f, 0.85f, 0.2f, 0.75f);
        [SerializeField] private float lightRange = 3.2f;
        [SerializeField] private float lightIntensity = 1.4f;

        private ParticleSystem auraParticles;
        private Light auraLight;
        private Material particleMat;
        private Texture2D softCircleTex;

        private void Awake()
        {
            CreateAuraParticles();
            CreateAuraLight();
        }

        public void OnReleased() => SetAuraActive(true);

        public void OnDelivered() => SetAuraActive(false);

        public void OnUndelivered() => SetAuraActive(true);

        private void SetAuraActive(bool active)
        {
            if (auraLight != null)
                auraLight.enabled = active;

            if (auraParticles == null)
                return;

            if (active && !auraParticles.isPlaying)
                auraParticles.Play();
            else if (!active && auraParticles.isPlaying)
                auraParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private void CreateAuraParticles()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
                return;

            softCircleTex = SoftParticleTextureUtility.CreateSoftCircle(32, 2.2f);
            particleMat = new Material(shader) { mainTexture = softCircleTex };

            GameObject go = new GameObject("GoldenAuraParticles");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0.55f, 0f);

            auraParticles = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = auraParticles.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.09f);
            main.startColor = auraColor;
            main.maxParticles = 24;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = auraParticles.emission;
            emission.rateOverTime = 10f;

            ParticleSystem.ShapeModule shape = auraParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.55f;

            if (go.TryGetComponent(out ParticleSystemRenderer renderer))
                renderer.sharedMaterial = particleMat;
        }

        private void CreateAuraLight()
        {
            GameObject lightGo = new GameObject("GoldenAuraLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 0.9f, 0f);

            auraLight = lightGo.AddComponent<Light>();
            auraLight.type = LightType.Point;
            auraLight.color = auraColor;
            auraLight.range = lightRange;
            auraLight.intensity = lightIntensity;
        }

        private void OnDestroy()
        {
            if (particleMat != null) Destroy(particleMat);
            if (softCircleTex != null) Destroy(softCircleTex);
        }
    }
}
