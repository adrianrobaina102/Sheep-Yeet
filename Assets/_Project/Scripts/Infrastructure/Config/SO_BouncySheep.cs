using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_BouncySheep", menuName = "Sheep Yeet/Config/Bouncy Sheep")]
    public sealed class SO_BouncySheep : SO_SheepConfig
    {
        public override SheepType Type => SheepType.Bouncy;
        [Header("Bouncy")]
        [SerializeField] private PhysicsMaterial bouncyMaterial;

        public PhysicsMaterial BouncyMaterial => bouncyMaterial;

        private void OnValidate()
        {
            type = SheepType.Bouncy;
        }
    }
}
