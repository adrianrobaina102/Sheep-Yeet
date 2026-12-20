using SheepYeet.Architecture.Model;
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
        private float sensitivity;
        private bool invertY;
        private float pitch;

        public void Initialize(SO_PlayerLook config, PlayerInputReader input)
        {
            this.config = config;
            this.input = input;
            sensitivity = config != null ? config.Sensitivity : 0.15f;
        }

        public void ApplySettings(UserSettings settings)
        {
            sensitivity = settings.Sensitivity;
            invertY = settings.InvertY;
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

            float deviceScale = input.IsLookFromGamepad ? config.GamepadLookSpeed * Time.deltaTime : 1f;
            Vector2 look = input.LookInput * (sensitivity * deviceScale);
            float yDelta = invertY ? look.y : -look.y;

            pitch = Mathf.Clamp(pitch + yDelta, config.MinPitch, config.MaxPitch);
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            playerBody.Rotate(Vector3.up * look.x);
        }
    }
}
