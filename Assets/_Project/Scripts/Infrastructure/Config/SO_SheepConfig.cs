using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_SheepConfig", menuName = "Sheep Yeet/Config/Sheep Common")]
    public sealed class SO_SheepConfig : ScriptableObject
    {
        [Header("Movement & Flee")]
        [SerializeField, Min(0f), Tooltip("Velocidad al pasear tranquila en estado Idle o dentro del corral.")] private float walkSpeed = 1.5f;
        [SerializeField, Min(0f), Tooltip("Velocidad al correr huyendo del jugador o tras un susto.")] private float fleeSpeed = 3.8f;
        [SerializeField, Min(0.5f), Tooltip("Distancia a la que detecta al jugador y empieza a huir.")] private float fleeRadius = 3.5f;
        [SerializeField, Min(0f), Tooltip("Rapidez de giro del modelo hacia la dirección a la que camina.")] private float turnSpeed = 8f;
        [SerializeField, Min(0.5f), Tooltip("Segundos entre cada cambio de rumbo o pausa al pasear.")] private float wanderInterval = 3f;
        [SerializeField, Min(0f), Tooltip("Segundos que queda aturdida en el suelo tras ser lanzada o golpeada.")] private float stunDuration = 1.5f;
        [SerializeField, Min(0f), Tooltip("Segundos máximos que aguanta en brazos antes de patalear y escaparse sola.")] private float maxHoldDuration = 4.5f;
        [SerializeField, Tooltip("Capa del jugador para detectar cuándo huir.")] private LayerMask playerLayer;
        [SerializeField, Tooltip("Capa del suelo pisable (Ground) para saber si ha aterrizado.")] private LayerMask groundLayer;

        public float WalkSpeed => walkSpeed;
        public float FleeSpeed => fleeSpeed;
        public float FleeRadius => fleeRadius;
        public float TurnSpeed => turnSpeed;
        public float WanderInterval => wanderInterval;
        public float StunDuration => stunDuration;
        public float MaxHoldDuration => maxHoldDuration;
        public LayerMask PlayerLayer => playerLayer;
        public LayerMask GroundLayer => groundLayer;

        [Header("Audio")]
        [SerializeField, Tooltip("Lista de balidos aleatorios que reproduce la oveja/cabra.")] private AudioClip[] bleatClips;
        [SerializeField, Min(1f), Tooltip("Tiempo mínimo en segundos entre balidos ambientales.")] private float minBleatInterval = 30f;
        [SerializeField, Min(1f), Tooltip("Tiempo máximo en segundos entre balidos ambientales.")] private float maxBleatInterval = 120f;
        [SerializeField, Range(0f, 0.3f), Tooltip("Variación aleatoria de tono (pitch) para que no suenen todas igual.")] private float pitchVariation = 0.1f;

        public AudioClip[] BleatClips => bleatClips;
        public float MinBleatInterval => minBleatInterval;
        public float MaxBleatInterval => Mathf.Max(minBleatInterval, maxBleatInterval);
        public float PitchVariation => pitchVariation;
    }
}
