using SheepYeet.Infrastructure.Adapters.Settings;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Menu
{
    public sealed class SettingsStation : MonoBehaviour
    {
        [SerializeField] private SettingsMenuUI settingsMenu;
        [SerializeField] private string screenLabel = "AJUSTES\n[Pulsa E]";

        private void Awake()
        {
            CreateScreenLabel();
        }

        private void OnEnable()
        {
            if (settingsMenu != null)
                settingsMenu.OnBackRequested += HandleBackRequested;
        }

        private void OnDisable()
        {
            if (settingsMenu != null)
                settingsMenu.OnBackRequested -= HandleBackRequested;
        }

        public void Interact()
        {
            if (settingsMenu == null)
            {
                Debug.Log("[SettingsStation] Pulsa E detectado, pero falta asignar SettingsMenuUI en el Inspector.");
                return;
            }

            if (!settingsMenu.IsOpen)
                settingsMenu.SetMenuOpen(true);
        }

        private void HandleBackRequested()
        {
            if (settingsMenu != null && settingsMenu.IsOpen)
                settingsMenu.SetMenuOpen(false);
        }

        private void CreateScreenLabel()
        {
            if (string.IsNullOrWhiteSpace(screenLabel))
                return;

            GameObject go = new GameObject("ScreenLabel");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, -0.62f);
            go.transform.localScale = new Vector3(1f / transform.localScale.x, 1f / transform.localScale.y, 1f);

            TextMeshPro label = go.AddComponent<TextMeshPro>();
            label.text = screenLabel;
            label.fontSize = 3.5f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.black;
        }
    }
}
