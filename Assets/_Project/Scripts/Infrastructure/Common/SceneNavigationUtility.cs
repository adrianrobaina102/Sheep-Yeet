using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Common
{
    /// <summary>
    /// Shared scene transition, application exit, and UI button cloning helpers.
    /// </summary>
    public static class SceneNavigationUtility
    {
        public static void ReloadActiveScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public static void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            if (!string.IsNullOrWhiteSpace(sceneName))
                SceneManager.LoadScene(sceneName);
        }

        public static void QuitApplication()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public static void SetButtonLabel(Button button, string text)
        {
            if (button == null)
                return;

            TMP_Text tmp = button.GetComponentInChildren<TMP_Text>(true);
            if (tmp != null)
            {
                tmp.text = text;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                return;
            }

            Text legacy = button.GetComponentInChildren<Text>(true);
            if (legacy != null)
                legacy.text = text;
        }

        public static Button CloneButton(
            Button template,
            string objectName,
            string label,
            Color backgroundColor,
            UnityAction onClick)
        {
            if (template == null || template.transform.parent == null)
                return null;

            GameObject cloneGo = Object.Instantiate(template.gameObject, template.transform.parent, false);
            cloneGo.name = objectName;

            Button button = cloneGo.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();
            if (onClick != null)
                button.onClick.AddListener(onClick);

            if (button.targetGraphic != null)
                button.targetGraphic.color = backgroundColor;

            SetButtonLabel(button, label);
            return button;
        }
    }
}
