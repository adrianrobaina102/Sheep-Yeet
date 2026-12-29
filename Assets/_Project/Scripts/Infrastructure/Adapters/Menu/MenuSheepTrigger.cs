using TMPro;
using UnityEngine;
using SheepYeet.Architecture.Model;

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
        [SerializeField] private MenuSheepAction action = MenuSheepAction.StartGame;
        [SerializeField] private string labelText = "START\n[Pulsa E]";
        [SerializeField] private float labelHeight = 1.6f;

        private TextMeshPro floatingLabel;

        private void Awake()
        {
            CreateFloatingLabel();
        }

        private void LateUpdate()
        {
            if (floatingLabel == null || Camera.main == null)
                return;

            Vector3 toCam = Camera.main.transform.position - floatingLabel.transform.position;
            toCam.y = 0f;
            if (toCam.sqrMagnitude > 0.001f)
                floatingLabel.transform.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
        }

        public void Interact()
        {
            switch (action)
            {

                case MenuSheepAction.QuitGame:
                    QuitGame();
                    break;

                case MenuSheepAction.StartGame:
                    PlayerPrefs.SetInt("SelectedMatchMode", (int)MatchMode.SinglePlayer);
                    PlayerPrefs.Save();
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Carlos");
                    break;

                case MenuSheepAction.Coop:
                    PlayerPrefs.SetInt("SelectedMatchMode", (int)MatchMode.CoopSplitScreen);
                    PlayerPrefs.Save();
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Carlos");
                    break;

                case MenuSheepAction.VS:
                    PlayerPrefs.SetInt("SelectedMatchMode", (int)MatchMode.VersusSplitScreen);
                    PlayerPrefs.Save();
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Carlos");
                    break;
            }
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
