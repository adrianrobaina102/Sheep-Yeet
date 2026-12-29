using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    public enum SpawnCategory
    {
        Sheep = 0,
        Goat = 1,
        Weapon = 2
    }

    [CreateAssetMenu(fileName = "SO_SpawnPointDefaults", menuName = "Sheep Yeet/Config/Spawn Point Defaults")]
    public sealed class SO_SpawnPointDefaults : ScriptableObject
    {
        [Header("Default Spawn Point Values")]
        [SerializeField, Tooltip("Nombre por defecto para nuevos puntos de spawn.")]
        private string defaultName = "Spawn Point";
        [SerializeField, Tooltip("Tipo por defecto: Sheep, Goat o Weapon.")]
        private SpawnCategory defaultType = SpawnCategory.Sheep;
        [SerializeField, Tooltip("Posición inicial por defecto.")]
        private Vector3 defaultPosition = Vector3.zero;
        [SerializeField, Min(0.5f), Tooltip("Radio de aparición por defecto.")]
        private float defaultRadius = 5f;
        [SerializeField, Min(0), Tooltip("Cantidad inicial que aparece al empezar la ronda.")]
        private int defaultInitialCount = 2;
        [SerializeField, Min(1), Tooltip("Máximo de objetos activos a la vez por punto de spawn.")]
        private int defaultMaxActive = 3;
        [SerializeField, Min(0.5f), Tooltip("Segundos entre reapariciones cuando falta alguno.")]
        private float defaultRespawnInterval = 6f;
        [SerializeField, Min(0f), Tooltip("Radio de comprobación para no spawnear dentro de obstáculos.")]
        private float obstacleCheckRadius = 0.75f;
        [SerializeField, Tooltip("Capas bloqueadas donde no puede aparecer un objeto.")]
        private LayerMask blockedLayers;

        public string DefaultName => defaultName;
        public SpawnCategory DefaultType => defaultType;
        public Vector3 DefaultPosition => defaultPosition;
        public float DefaultRadius => defaultRadius;
        public int DefaultInitialCount => defaultInitialCount;
        public int DefaultMaxActive => defaultMaxActive;
        public float DefaultRespawnInterval => defaultRespawnInterval;
        public float ObstacleCheckRadius => obstacleCheckRadius;
        public LayerMask BlockedLayers => blockedLayers;
    }
}
