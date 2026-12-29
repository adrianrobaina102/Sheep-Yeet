using SheepYeet.Architecture.Model;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    public sealed class SheepDebugLabel : MonoBehaviour
    {
        private const float HeightOffset = 1.55f;
        private const float FontSize = 3.2f;

        private Transform cameraTransform;

        public static void Attach(GameObject owner, SheepType type)
        {
            var labelObject = new GameObject("TypeLabel");
            labelObject.transform.SetParent(owner.transform, false);
            labelObject.transform.localPosition = new Vector3(0f, HeightOffset, 0f);

            var tmp = labelObject.AddComponent<TextMeshPro>();
            tmp.text = GetSpanishName(type);
            tmp.fontSize = FontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.outlineWidth = 0.2f;
            tmp.outlineColor = Color.black;

            labelObject.AddComponent<SheepDebugLabel>();
        }

        private void Start()
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
                cameraTransform = mainCam.transform;
        }

        private void LateUpdate()
        {
            if (cameraTransform != null)
                transform.forward = cameraTransform.forward;
        }

        private static string GetSpanishName(SheepType type)
        {
            return type switch
            {
                SheepType.Normal => "Normal",
                SheepType.Golden => "Dorada (x4)",
                SheepType.Balloon => "Globo",
                SheepType.Explosive => "Explosiva",
                SheepType.Bouncy => "Rebotona",
                SheepType.ScreamerGoat => "Cabra Gritona",
                SheepType.ChargeSheepGoat => "Cabra Embiste Ovejas",
                SheepType.ChargePlayerGoat => "Cabra Embiste Jugador",
                _ => type.ToString()
            };
        }
    }
}
