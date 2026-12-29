using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    public sealed class AmbientFarmDust : MonoBehaviour
    {
        [Header("Dust Motes")]
        [SerializeField] private float areaRadius = 25f;
        [SerializeField] private float areaHeight = 7f;
        [SerializeField, Min(10)] private int maxDustParticles = 90;
        [SerializeField] private Color dustColor = new Color(1f, 0.94f, 0.75f, 0.30f);

        [Header("Perimeter Leaves")]
        [SerializeField] private float treeRingRadius = 26f;
        [SerializeField] private float canopyHeight = 7.5f;
        [SerializeField, Min(5)] private int maxLeafParticles = 45;

        private Texture2D softCircleTex;
        private Material dustMaterial;
        private Material leafMaterial;

        private void Awake()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
                return;

            softCircleTex = SoftParticleTextureUtility.CreateSoftCircle(64, 2.2f);
            dustMaterial = CreateParticleMaterial(shader, softCircleTex);
            leafMaterial = CreateParticleMaterial(shader, softCircleTex);

            CreateDustEmitter();
            CreateLeafEmitter();
        }

        private void CreateDustEmitter()
        {
            GameObject go = new GameObject("AmbientDustParticles");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, areaHeight * 0.5f, 0f);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 11f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.12f, 0.35f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.055f);
            main.startColor = dustColor;
            main.maxParticles = maxDustParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 11f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(areaRadius * 2f, areaHeight, areaRadius * 2f);

            ParticleSystem.VelocityOverLifetimeModule vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-0.22f, 0.45f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.06f, 0.14f);
            vel.z = new ParticleSystem.MinMaxCurve(-0.22f, 0.22f);

            ApplySoftFade(ps);
            AssignMaterial(go, dustMaterial);
        }

        private void CreateLeafEmitter()
        {
            GameObject go = new GameObject("AmbientTreeLeaves");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, canopyHeight, 0f);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 12f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.13f);
            main.gravityModifier = 0.035f;
            main.maxParticles = maxLeafParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.55f, 0.78f, 0.34f, 0.65f),
                new Color(0.92f, 0.74f, 0.30f, 0.65f));

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 4.5f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = treeRingRadius;
            shape.radiusThickness = 0.2f;

            ParticleSystem.VelocityOverLifetimeModule vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-0.35f, 0.55f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.15f, 0.05f);
            vel.z = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);

            ApplySoftFade(ps);
            AssignMaterial(go, leafMaterial);
        }

        private static void ApplySoftFade(ParticleSystem ps)
        {
            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(1f, 0.18f),
                    new GradientAlphaKey(1f, 0.75f),
                    new GradientAlphaKey(0f, 1f)
                });
            col.color = gradient;
        }

        private static void AssignMaterial(GameObject go, Material mat)
        {
            if (go.TryGetComponent(out ParticleSystemRenderer renderer))
                renderer.sharedMaterial = mat;
        }

        private static Material CreateParticleMaterial(Shader shader, Texture2D tex)
        {
            Material mat = new Material(shader);
            mat.mainTexture = tex;
            return mat;
        }

        private void OnDestroy()
        {
            if (dustMaterial != null) Destroy(dustMaterial);
            if (leafMaterial != null) Destroy(leafMaterial);
            if (softCircleTex != null) Destroy(softCircleTex);
        }
    }
}
