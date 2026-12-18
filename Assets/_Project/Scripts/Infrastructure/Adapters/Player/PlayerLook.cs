using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private Transform playerBody;
        [SerializeField] private Transform cameraTransform;

        private SO_PlayerLook config;
        private PlayerInputReader input;
        private float pitch;

        public void Initialize(SO_PlayerLook config, PlayerInputReader input)
        {
            this.config = config;
            this.input = input;
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            if (config == null || input == null || playerBody == null || cameraTransform == null)
                return;

            Vector2 look = input.LookInput * config.Sensitivity;

            pitch = Mathf.Clamp(pitch - look.y, config.MinPitch, config.MaxPitch);
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            playerBody.Rotate(Vector3.up * look.x);
        }
    }
}
