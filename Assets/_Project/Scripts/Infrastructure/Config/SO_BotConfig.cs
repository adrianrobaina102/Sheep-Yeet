using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_BotConfig", menuName = "Sheep Yeet/Config/Bot Farmer Config")]
    public sealed class SO_BotConfig : ScriptableObject
    {
        [Header("Movement & Navigation")]
        [SerializeField, Min(1f), Tooltip("Velocidad base de desplazamiento antes de aplicar el autoajuste y eventos.")]
        private float baseMoveSpeed = 6.5f;
        [SerializeField, Min(1f), Tooltip("Aceleración horizontal al moverse y frenar.")]
        private float acceleration = 28f;
        [SerializeField, Min(1f), Tooltip("Velocidad de giro hacia el objetivo.")]
        private float turnSpeed = 10f;
        [SerializeField, Min(0.5f), Tooltip("Distancia de raycasts frontales para esquivar obstáculos.")]
        private float obstacleAvoidDistance = 2.0f;
        [SerializeField, Min(1f), Tooltip("Impulso vertical si se atasca frente a un obstáculo bajo.")]
        private float jumpImpulse = 6.5f;
        [SerializeField, Tooltip("Capas consideradas obstáculo al esquivar.")]
        private LayerMask obstacleMask = 12297; // Default + Ground + Prop + Boundary
        [SerializeField, Tooltip("Capa del suelo pisable para comprobar si toca tierra.")]
        private LayerMask groundMask = 905;

        [Header("Grab, Carry & Throw")]
        [SerializeField, Min(0.5f), Tooltip("Distancia máxima para agarrar una oveja libre.")]
        private float grabDistance = 2.6f;
        [SerializeField, Min(1f), Tooltip("Velocidad de seguimiento de la oveja sujeta hacia HoldPoint.")]
        private float holdSmoothSpeed = 18f;
        [SerializeField, Min(2f), Tooltip("Distancia al corral desde la que lanza la oveja.")]
        private float throwTriggerDistance = 7.2f;
        [SerializeField, Min(2f), Tooltip("Fuerza horizontal al lanzar la oveja hacia el corral.")]
        private float throwForce = 12.5f;
        [SerializeField, Min(0f), Tooltip("Fuerza vertical al lanzar la oveja.")]
        private float upwardThrowForce = 5.4f;
        [SerializeField, Range(0f, 30f), Tooltip("Imprecisión angular humana al lanzar al corral.")]
        private float aimNoiseDegrees = 8f;
        [SerializeField, Min(0f), Tooltip("Micro-pausa mínima humana tras agarrar o decidir.")]
        private float minMicroPause = 0.4f;
        [SerializeField, Min(0f), Tooltip("Micro-pausa máxima humana tras agarrar o decidir.")]
        private float maxMicroPause = 1.2f;
        [SerializeField, Min(0.5f), Tooltip("Diferencia máxima de altura sobre el bot para ignorar ovejas en tejados (ej. Dorada).")]
        private float maxHeightReachDifference = 3.2f;
        [SerializeField, Min(0f), Tooltip("Radio en el que prioriza ovejas sueltas caídas en el suelo (relevo 2v2).")]
        private float groundRelayRadius = 4.5f;

        [Header("Aggro, Weapons & Stun")]
        [SerializeField, Min(1), Tooltip("Golpes del jugador necesarios para entrar en estado Enraged.")]
        private int aggroThreshold = 2;
        [SerializeField, Min(1f), Tooltip("Duración máxima de la persecución en estado Enraged.")]
        private float maxRageSeconds = 8f;
        [SerializeField, Range(0f, 1f), Tooltip("Probabilidad en 2v2 de llamar al compañero para vengarse juntos.")]
        private float duoRageChance = 0.5f;
        [SerializeField, Min(1f), Tooltip("Radio de búsqueda de armas cercanas en el suelo al enfadarse.")]
        private float weaponSearchRadius = 10f;
        [SerializeField, Tooltip("Capa de armas recogibles en el suelo.")]
        private LayerMask weaponMask = 64; // Weapon layer
        [SerializeField, Min(0.5f), Tooltip("Distancia de golpeo contra el jugador en estado Enraged.")]
        private float meleeAttackRange = 2.2f;
        [SerializeField, Min(1f), Tooltip("Empuje horizontal al golpear al jugador en estado Enraged.")]
        private float meleeHitForce = 12f;
        [SerializeField, Min(0f), Tooltip("Impulso vertical al golpear al jugador.")]
        private float meleeUpwardForce = 5f;
        [SerializeField, Min(0.05f), Tooltip("Duración de knockback aplicado al jugador golpeado.")]
        private float playerKnockbackDuration = 0.35f;
        [SerializeField, Min(0.2f), Tooltip("Segundos aturdido tras recibir golpe, embestida o explosión.")]
        private float stunDuration = 1.5f;

        public float BaseMoveSpeed => baseMoveSpeed;
        public float Acceleration => acceleration;
        public float TurnSpeed => turnSpeed;
        public float ObstacleAvoidDistance => obstacleAvoidDistance;
        public float JumpImpulse => jumpImpulse;
        public LayerMask ObstacleMask => obstacleMask;
        public LayerMask GroundMask => groundMask;

        public float GrabDistance => grabDistance;
        public float HoldSmoothSpeed => holdSmoothSpeed;
        public float ThrowTriggerDistance => throwTriggerDistance;
        public float ThrowForce => throwForce;
        public float UpwardThrowForce => upwardThrowForce;
        public float AimNoiseDegrees => aimNoiseDegrees;
        public float MinMicroPause => minMicroPause;
        public float MaxMicroPause => Mathf.Max(minMicroPause, maxMicroPause);
        public float MaxHeightReachDifference => maxHeightReachDifference;
        public float GroundRelayRadius => groundRelayRadius;

        public int AggroThreshold => aggroThreshold;
        public float MaxRageSeconds => maxRageSeconds;
        public float DuoRageChance => duoRageChance;
        public float WeaponSearchRadius => weaponSearchRadius;
        public LayerMask WeaponMask => weaponMask;
        public float MeleeAttackRange => meleeAttackRange;
        public float MeleeHitForce => meleeHitForce;
        public float MeleeUpwardForce => meleeUpwardForce;
        public float PlayerKnockbackDuration => playerKnockbackDuration;
        public float StunDuration => stunDuration;
    }
}
