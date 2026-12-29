using UnityEngine;
using UnityEngine.Rendering;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    public sealed class CircleBoundaryManager : MonoBehaviour
    {
        [Header("Player Hit Visual (Quad)")]
        [SerializeField] private LayerMask playerLayer = 1 << 8;
        [SerializeField] private Color hitColor = new Color(1f, 0.25f, 0.25f, 0.55f);
        [SerializeField, Min(1f)] private float patchSize = 6.5f;
        [SerializeField, Min(0.1f)] private float displayDuration = 0.6f;

        [Header("Sheep & Other Hit Visual (VFX)")]
        [SerializeField] private GameObject nonPlayerHitVfxPrefab;
        [SerializeField, Min(0.2f)] private float vfxLifetime = 2f;

        private BoundaryWall[] walls;
        private Material sharedPatchMaterial;

        private void Awake()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                sharedPatchMaterial = new Material(shader);
                sharedPatchMaterial.color = hitColor;
            }

            walls = GetComponentsInChildren<BoundaryWall>(true);
            for (int i = 0; i < walls.Length; i++)
                walls[i].OnHit += HandleWallHit;
        }

        private void OnDestroy()
        {
            if (walls != null)
            {
                for (int i = 0; i < walls.Length; i++)
                {
                    if (walls[i] != null)
                        walls[i].OnHit -= HandleWallHit;
                }
            }

            if (sharedPatchMaterial != null)
                Destroy(sharedPatchMaterial);
        }

        private void HandleWallHit(BoundaryWall wall, Vector3 hitPoint, int hitLayer)
        {
            if ((playerLayer.value & (1 << hitLayer)) != 0)
            {
                SpawnPlayerHitQuad(wall, hitPoint);
                return;
            }

            SpawnNonPlayerHitVfx(wall, hitPoint);
        }

        private void SpawnPlayerHitQuad(BoundaryWall wall, Vector3 hitPoint)
        {
            if (sharedPatchMaterial == null)
                return;

            sharedPatchMaterial.color = hitColor;

            Vector3 pos = hitPoint - wall.transform.forward * 0.35f;
            pos.y = Mathf.Max(pos.y, patchSize * 0.5f);

            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "BoundaryHitQuad";
            quad.transform.SetPositionAndRotation(pos, wall.transform.rotation);
            quad.transform.localScale = new Vector3(patchSize, patchSize, 1f);

            if (quad.TryGetComponent(out Collider col))
                Destroy(col);

            if (quad.TryGetComponent(out MeshRenderer renderer))
            {
                renderer.sharedMaterial = sharedPatchMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            Destroy(quad, displayDuration);
        }

        private void SpawnNonPlayerHitVfx(BoundaryWall wall, Vector3 hitPoint)
        {
            if (nonPlayerHitVfxPrefab == null)
                return;

            Vector3 pos = hitPoint - wall.transform.forward * 0.35f;
            GameObject vfx = Instantiate(nonPlayerHitVfxPrefab, pos, Quaternion.LookRotation(-wall.transform.forward));
            Destroy(vfx, vfxLifetime);
        }
    }
}
