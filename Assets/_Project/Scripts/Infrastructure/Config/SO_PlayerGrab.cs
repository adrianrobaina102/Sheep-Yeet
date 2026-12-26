using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_PlayerGrab", menuName = "Sheep Yeet/Config/Player Grab")]
    public sealed class SO_PlayerGrab : ScriptableObject
    {
        [Header("Grab")]
        [SerializeField, Min(0.5f), Tooltip("Distancia máxima desde la cámara a la que puedes coger objetos.")] private float grabDistance = 3f;
        [SerializeField, Min(0f), Tooltip("Radio de tolerancia para detectar objetos sin tener que apuntar al píxel exacto.")] private float grabRadius = 0.25f;
        [SerializeField, Min(1f), Tooltip("Velocidad con la que el objeto cogido sigue al punto de sujeción.")] private float holdSmoothSpeed = 15f;
        [SerializeField, Tooltip("Capas (Layers) que se pueden agarrar (Weapon, Sheet, Goat).")] private LayerMask grabbableLayer;

        [Header("Throw")]
        [SerializeField, Min(0f), Tooltip("Fuerza mínima del lanzamiento con un toque corto.")] private float minThrowForce = 6f;
        [SerializeField, Min(0f), Tooltip("Fuerza máxima del lanzamiento cuando la barra de carga llega al 100%.")] private float maxThrowForce = 22f;
        [SerializeField, Min(0.1f), Tooltip("Velocidad a la que sube y baja la barra de carga al mantener pulsado.")] private float chargeSpeed = 1.6f;
        [SerializeField, Min(0f), Tooltip("Impulso vertical extra al lanzar para darle arco parabólico.")] private float upwardThrowForce = 3f;

        public float GrabDistance => grabDistance;
        public float GrabRadius => grabRadius;
        public float HoldSmoothSpeed => holdSmoothSpeed;
        public LayerMask GrabbableLayer => grabbableLayer;
        public float MinThrowForce => minThrowForce;
        public float MaxThrowForce => maxThrowForce;
        public float ChargeSpeed => chargeSpeed;
        public float UpwardThrowForce => upwardThrowForce;
    }
}
