using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(menuName = "SheepYeet/Melee Weapon", fileName = "SO_MeleeWeapon")]
    public sealed class SO_MeleeWeapon : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField, Tooltip("Nombre visible del arma en el HUD de durabilidad.")] private string weaponName = "Toy Hammer";

        [Header("Combat & Physics")]
        [SerializeField, Min(0f), Tooltip("Empuje mínimo al dar un golpe rápido sin cargar.")] private float minForce = 6f;
        [SerializeField, Min(0f), Tooltip("Empuje máximo al soltar el golpe con la barra cargada al 100%.")] private float maxForce = 16f;
        [SerializeField, Min(0.1f), Tooltip("Velocidad a la que se llena la barra de carga al mantener el ataque.")] private float chargeSpeed = 1.6f;
        [SerializeField, Min(0f), Tooltip("Impulso vertical extra para levantar por los aires al objetivo golpeado.")] private float upwardForce = 5.5f;
        [SerializeField, Min(0.1f), Tooltip("Alcance hacia delante del golpe desde el jugador.")] private float range = 2.4f;
        [SerializeField, Min(0.1f), Tooltip("Grosor/radio de la cápsula de impacto del golpe.")] private float hitRadius = 1.0f;
        [SerializeField, Min(0f), Tooltip("Tiempo de espera (segundos) entre un golpe y el siguiente.")] private float cooldown = 0.55f;
        [SerializeField, Min(0), Tooltip("Número de impactos antes de romperse (0 = infinita).")] private int maxDurability = 0;
        [SerializeField, Tooltip("Capas que reciben el golpe (Sheet, Player, Goat).")] private LayerMask hitLayerMask = ~0;

        [Header("Visual Swing")]
        [SerializeField, Tooltip("Retardo (s) desde que empieza la animación hasta que aplica el golpe.")] private float hitDelay = 0.1f;
        [SerializeField, Tooltip("Duración total de la animación visual del golpe.")] private float swingDuration = 0.25f;
        [SerializeField, Tooltip("Ángulo máximo de rotación del arma al golpear.")] private float swingAngle = 65f;

        [Header("Feedback")]
        [SerializeField, Tooltip("Sonido al agitar el arma en el aire.")] private AudioClip swingClip;
        [SerializeField, Tooltip("Sonido al impactar contra una oveja, cabra o jugador.")] private AudioClip hitClip;
        [SerializeField, Tooltip("Prefab de partículas que aparece en el punto de impacto.")] private GameObject hitVfxPrefab;
        [SerializeField, Min(0.1f), Tooltip("Escala visual de las partículas de impacto.")] private float hitVfxScale = 0.45f;

        public string WeaponName => weaponName;
        public float MinForce => minForce;
        public float MaxForce => maxForce;
        public float ChargeSpeed => chargeSpeed;
        public float UpwardForce => upwardForce;
        public float Range => range;
        public float HitRadius => hitRadius;
        public float Cooldown => cooldown;
        public int MaxDurability => maxDurability;
        public LayerMask HitLayerMask => hitLayerMask;
        public float HitDelay => hitDelay;
        public float SwingDuration => swingDuration;
        public float SwingAngle => swingAngle;
        public AudioClip SwingClip => swingClip;
        public AudioClip HitClip => hitClip;
        public GameObject HitVfxPrefab => hitVfxPrefab;
        public float HitVfxScale => hitVfxScale;

        public WeaponData ToWeaponData()
        {
            return new WeaponData(minForce, maxForce, chargeSpeed, upwardForce, range, hitRadius, cooldown, maxDurability);
        }
    }
}
