using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Common;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Adapters.Menu
{
    public enum MenuSheepAction
    {
        StartGame = 0,
        QuitGame = 1,
        Coop = 2,
        VS = 3
    }

    public sealed class MenuSheepTrigger : MonoBehaviour
    {
        private const string DefaultArenaScene = "RanchArena";

        [SerializeField] private MenuSheepAction action = MenuSheepAction.StartGame;
        [SerializeField] private string labelText = "START\n[Pulsa E]";
        [SerializeField] private float labelHeight = 1.6f;

        private TextMeshPro floatingLabel;
        private bool lastUsingGamepad;

        private void Awake()
        {
            CreateFloatingLabel();
        }

        private void LateUpdate()
        {
            if (floatingLabel == null)
                return;

            UpdatePromptForActiveDevice();

            if (Camera.main == null)
                return;

            Vector3 toCam = Camera.main.transform.position - floatingLabel.transform.position;
            toCam.y = 0f;
            if (toCam.sqrMagnitude > 0.001f)
                floatingLabel.transform.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
        }

        private void UpdatePromptForActiveDevice()
        {
            if (string.IsNullOrWhiteSpace(labelText))
                return;

            bool usingGamepad = Gamepad.current != null
                && (Keyboard.current == null || Gamepad.current.lastUpdateTime > Keyboard.current.lastUpdateTime);
            if (usingGamepad == lastUsingGamepad)
                return;

            lastUsingGamepad = usingGamepad;
            floatingLabel.text = usingGamepad
                ? labelText.Replace("[Pulsa E]", "[Pulsa X / Cuadrado]")
                : labelText;
        }

        public void Interact()
        {
            switch (action)
            {

                case MenuSheepAction.QuitGame:
                    QuitGame();
                    break;

                case MenuSheepAction.StartGame:
                    StartMatch(MatchMode.SinglePlayer);
                    break;

                case MenuSheepAction.Coop:
                    StartMatch(MatchMode.CoopSplitScreen);
                    break;

                case MenuSheepAction.VS:
                    StartMatch(MatchMode.VersusSplitScreen);
                    break;
            }
        }

        private static void StartMatch(MatchMode mode)
        {
            PlayerPrefs.SetInt("SelectedMatchMode", (int)mode);
            PlayerPrefs.Save();
            SceneNavigationUtility.LoadScene(DefaultArenaScene);
        }

        private void CreateFloatingLabel()
        {
            if (string.IsNullOrWhiteSpace(labelText))
                return;

            GameObject go = new GameObject("ActionLabel");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, labelHeight, 0f);

            floatingLabel = go.AddComponent<TextMeshPro>();
            floatingLabel.text = labelText;
            floatingLabel.fontSize = 4f;
            floatingLabel.fontStyle = FontStyles.Bold;
            floatingLabel.alignment = TextAlignmentOptions.Center;
            floatingLabel.color = Color.white;
        }

        private static void QuitGame()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
