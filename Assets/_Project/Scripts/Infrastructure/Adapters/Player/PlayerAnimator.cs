using SheepYeet.Infrastructure.Common;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerAnimator : MonoBehaviour
    {
        private static readonly Color Player1BodyColor = new Color(0.22f, 0.55f, 1f, 1f);
        private static readonly Color Player1HatColor = new Color(0.14f, 0.34f, 0.72f, 1f);
        private static readonly Color Player2BodyColor = new Color(0.24f, 0.80f, 0.44f, 1f);
        private static readonly Color Player2HatColor = new Color(0.14f, 0.52f, 0.28f, 1f);

        public void Initialize(Camera playerCamera, int headLayer, int playerIndex)
        {
            Color body = playerIndex == 0 ? Player1BodyColor : Player2BodyColor;
            Color hat = playerIndex == 0 ? Player1HatColor : Player2HatColor;
            CapsuleFarmerVisuals.BuildCapsuleVisual(transform, body, hat, headLayer, playerCamera);
        }
    }
}
