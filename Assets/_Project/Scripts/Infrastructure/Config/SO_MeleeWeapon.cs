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
        [SerializeField] private float force = 20f;
        [SerializeField] private float upwardForce = 6f;
        [SerializeField] private float range = 2.4f;
        [SerializeField] private float hitRadius = 1.0f;
        [SerializeField] private float cooldown = 0.55f;
        [SerializeField] private int maxDurability = 0;
        [SerializeField] private LayerMask hitLayerMask = ~0;

        [Header("Visual Swing")]
        [SerializeField] private float hitDelay = 0.1f;
        [SerializeField] private float swingDuration = 0.25f;
        [SerializeField] private float swingAngle = 65f;

        [Header("Feedback")]
        [SerializeField] private AudioClip swingClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private GameObject hitVfxPrefab;

        public string WeaponName => weaponName;
        public float Force => force;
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

        public WeaponData ToWeaponData()
        {
            return new WeaponData(force, upwardForce, range, hitRadius, cooldown, maxDurability);
        }
    }
}
