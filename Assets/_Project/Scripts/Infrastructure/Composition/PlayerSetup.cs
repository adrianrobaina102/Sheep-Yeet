using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Composition
{
    public sealed class PlayerSetup : MonoBehaviour
    {
        [SerializeField] private SO_PlayerMovement playerConfig;
        [SerializeField] private SO_PlayerLook lookConfig;
        [SerializeField] private PlayerInputReader playerInput;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerJump playerJump;
        [SerializeField] private PlayerLook playerLook;

        private void Awake()
        {
            playerMovement.Initialize(playerConfig, playerInput);
            playerJump.Initialize(playerConfig, playerInput);
            playerLook.Initialize(lookConfig, playerInput);
        }
    }
}
