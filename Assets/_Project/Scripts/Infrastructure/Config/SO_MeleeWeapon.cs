using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(menuName = "SheepYeet/Melee Weapon", fileName = "SO_MeleeWeapon")]
    public sealed class SO_MeleeWeapon : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string weaponName = "Toy Hammer";

        [Header("Combat & Physics")]
        [SerializeField, Min(0f)] private float minForce = 6f;
        [SerializeField, Min(0f)] private float maxForce = 16f;
        [SerializeField, Min(0.1f)] private float chargeSpeed = 1.6f;
        [SerializeField, Min(0f)] private float upwardForce = 5.5f;
        [SerializeField, Min(0.1f)] private float range = 2.4f;
        [SerializeField, Min(0.1f)] private float hitRadius = 1.0f;
        [SerializeField, Min(0f)] private float cooldown = 0.55f;
        [SerializeField, Min(0)] private int maxDurability = 0;
        [SerializeField] private LayerMask hitLayerMask = ~0;

        [Header("Visual Swing")]
        [SerializeField] private float hitDelay = 0.1f;
        [SerializeField] private float swingDuration = 0.25f;
        [SerializeField] private float swingAngle = 65f;

        [Header("Feedback")]
        [SerializeField] private AudioClip swingClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private GameObject hitVfxPrefab;
        [SerializeField, Min(0.1f)] private float hitVfxScale = 0.45f;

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
