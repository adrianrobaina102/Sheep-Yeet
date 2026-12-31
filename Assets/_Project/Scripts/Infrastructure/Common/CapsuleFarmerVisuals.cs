using UnityEngine;

namespace SheepYeet.Infrastructure.Common
{
    /// <summary>
    /// Builds a consistent stylized capsule farmer visual with eyes and hat for both human players and bots.
    /// </summary>
    public static class CapsuleFarmerVisuals
    {
        private const string HeadPropsName = "BotHeadProps";
        private static Mesh cachedCapsuleMesh;

        public static MeshRenderer BuildCapsuleVisual(
            Transform root,
            Color bodyColor,
            Color hatColor,
            int headLayer = -1,
            Camera localCamera = null)
        {
            if (root == null)
                return null;

            RemoveLegacyHumanoidVisual(root);
            MeshRenderer bodyRenderer = EnsureCapsuleBody(root, bodyColor);
            Transform props = EnsureHeadProps(root, hatColor);

            if (headLayer >= 0)
            {
                if (localCamera != null)
                    localCamera.cullingMask &= ~(1 << headLayer);
                SetLayerRecursively(props, headLayer);
            }

            return bodyRenderer;
        }

        public static void SetBodyColor(MeshRenderer renderer, Color color)
        {
            if (renderer != null)
                renderer.material.color = color;
        }

        private static void RemoveLegacyHumanoidVisual(Transform root)
        {
            Transform oldVisual = root.Find("VisualModel");
            if (oldVisual != null)
                Object.Destroy(oldVisual.gameObject);
        }

        private static MeshRenderer EnsureCapsuleBody(Transform root, Color bodyColor)
        {
            MeshFilter mf = root.GetComponent<MeshFilter>();
            if (mf == null)
                mf = root.gameObject.AddComponent<MeshFilter>();

            if (mf.sharedMesh == null)
                mf.sharedMesh = GetCapsuleMesh();

            MeshRenderer renderer = root.GetComponent<MeshRenderer>();
            if (renderer == null)
                renderer = root.gameObject.AddComponent<MeshRenderer>();

            renderer.enabled = true;
            renderer.material.color = bodyColor;
            return renderer;
        }

        private static Transform EnsureHeadProps(Transform root, Color hatColor)
        {
            Transform existing = root.Find(HeadPropsName);
            if (existing != null)
                return existing;

            GameObject props = new GameObject(HeadPropsName);
            props.transform.SetParent(root, false);

            CreateVisualPart(props.transform, PrimitiveType.Sphere, new Vector3(-0.18f, 0.52f, 0.43f), new Vector3(0.18f, 0.18f, 0.12f), Color.white);
            CreateVisualPart(props.transform, PrimitiveType.Sphere, new Vector3(0.18f, 0.52f, 0.43f), new Vector3(0.18f, 0.18f, 0.12f), Color.white);
            CreateVisualPart(props.transform, PrimitiveType.Sphere, new Vector3(-0.18f, 0.52f, 0.48f), new Vector3(0.08f, 0.08f, 0.08f), Color.black);
            CreateVisualPart(props.transform, PrimitiveType.Sphere, new Vector3(0.18f, 0.52f, 0.48f), new Vector3(0.08f, 0.08f, 0.08f), Color.black);
            CreateVisualPart(props.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.96f, 0f), new Vector3(0.9f, 0.07f, 0.9f), hatColor);
            CreateVisualPart(props.transform, PrimitiveType.Cylinder, new Vector3(0f, 1.12f, 0f), new Vector3(0.55f, 0.16f, 0.55f), hatColor * 0.85f);

            return props.transform;
        }

        private static void CreateVisualPart(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 localScale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            Collider col = part.GetComponent<Collider>();
            if (col != null)
                Object.Destroy(col);

            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;
            Renderer r = part.GetComponent<Renderer>();
            if (r != null)
                r.material.color = color;
        }

        private static Mesh GetCapsuleMesh()
        {
            if (cachedCapsuleMesh != null)
                return cachedCapsuleMesh;

            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            cachedCapsuleMesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(temp);
            return cachedCapsuleMesh;
        }

        private static void SetLayerRecursively(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            for (int i = 0; i < root.childCount; i++)
                SetLayerRecursively(root.GetChild(i), layer);
        }
    }
}
