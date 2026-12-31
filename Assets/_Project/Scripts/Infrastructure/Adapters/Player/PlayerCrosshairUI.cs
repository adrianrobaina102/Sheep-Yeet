using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Adapters.Menu;
using SheepYeet.Infrastructure.Adapters.Sheep;
using SheepYeet.Infrastructure.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerCrosshairUI : MonoBehaviour
    {
        private const float BaseDotSize = 7f;
        private const float ActiveDotSize = 11f;
        private const float PromptOffsetY = -28f;

        private static readonly Color DefaultColor = new Color(1f, 1f, 1f, 0.85f);
        private static readonly Color SheepColor = new Color(0.35f, 0.96f, 0.48f, 0.98f);
        private static readonly Color WeaponColor = new Color(1f, 0.84f, 0.25f, 0.98f);
        private static readonly Color MenuColor = new Color(0.4f, 0.88f, 1f, 0.98f);

        private Transform cameraTransform;
        private Camera playerCamera;
        private PlayerGrab playerGrab;
        private SO_PlayerGrab grabConfig;

        private RectTransform rootRect;
        private Image dotImage;
        private TMP_Text promptText;
        private string grabKeyLabel = "E";
        private string throwKeyLabel = "Q";
        private bool isMinimalHud;
        private bool isVisible = true;
        private Vector2 lastAnchor = new Vector2(-1f, -1f);

        public void Initialize(
            Transform hudParent,
            Camera cameraComponent,
            Transform camTransform,
            PlayerGrab grab,
            SO_PlayerGrab config,
            UserSettings settings,
            int playerIndex)
        {
            playerCamera = cameraComponent;
            cameraTransform = camTransform;
            playerGrab = grab;
            grabConfig = config;

            BuildUI(hudParent, playerIndex);
            ApplySettings(settings);
        }

        public void ApplySettings(UserSettings settings)
        {
            grabKeyLabel = FormatKey(settings.GrabKey);
            throwKeyLabel = FormatKey(settings.DropThrowKey);
            SetMinimalHud(settings.MinimalHud);
        }

        public void SetMinimalHud(bool minimal)
        {
            isMinimalHud = minimal;
            if (isMinimalHud && promptText != null)
                promptText.gameObject.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            isVisible = visible;
            if (rootRect != null)
                rootRect.gameObject.SetActive(visible && isActiveAndEnabled);
        }

        private void OnEnable()
        {
            if (rootRect != null)
                rootRect.gameObject.SetActive(isVisible);
        }

        private void OnDisable()
        {
            if (rootRect != null)
                rootRect.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (rootRect != null)
                Destroy(rootRect.gameObject);
        }

        private void LateUpdate()
        {
            if (rootRect == null || !isVisible)
                return;

            SyncViewportCenter();
            UpdateTargetFeedback();
        }

        private void SyncViewportCenter()
        {
            Vector2 center = playerCamera != null ? playerCamera.rect.center : new Vector2(0.5f, 0.5f);
            if ((center - lastAnchor).sqrMagnitude < 0.00001f)
                return;

            lastAnchor = center;
            rootRect.anchorMin = center;
            rootRect.anchorMax = center;
            rootRect.anchoredPosition = Vector2.zero;
        }

        private void UpdateTargetFeedback()
        {
            if (playerGrab != null && playerGrab.IsHolding)
            {
                SetVisual(MenuColor, ActiveDotSize, $"[{grabKeyLabel}] Soltar | [{throwKeyLabel}] Lanzar");
                return;
            }

            if (cameraTransform == null || grabConfig == null)
            {
                SetVisual(DefaultColor, BaseDotSize, null);
                return;
            }

            if (TryInspectTarget(out Color tint, out string prompt))
                SetVisual(tint, ActiveDotSize, prompt);
            else
                SetVisual(DefaultColor, BaseDotSize, null);
        }

        private bool TryInspectTarget(out Color tint, out string prompt)
        {
            tint = DefaultColor;
            prompt = null;

            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, grabConfig.GrabDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                if (TryDescribeHit(hit.collider, out tint, out prompt))
                    return true;
            }

            if (grabConfig.GrabRadius > 0f &&
                Physics.SphereCast(ray, grabConfig.GrabRadius, out hit, grabConfig.GrabDistance, grabConfig.GrabbableLayer, QueryTriggerInteraction.Ignore))
            {
                return TryDescribeHit(hit.collider, out tint, out prompt);
            }

            return false;
        }

        private bool TryDescribeHit(Collider hitCollider, out Color tint, out string prompt)
        {
            tint = DefaultColor;
            prompt = null;
            if (hitCollider == null)
                return false;

            if (hitCollider.GetComponentInParent<SettingsStation>() != null)
            {
                tint = MenuColor;
                prompt = $"[{grabKeyLabel}] Ajustes";
                return true;
            }

            if (hitCollider.GetComponentInParent<MenuSheepTrigger>() != null)
            {
                tint = MenuColor;
                prompt = $"[{grabKeyLabel}] Jugar / Elegir";
                return true;
            }

            if ((grabConfig.GrabbableLayer.value & (1 << hitCollider.gameObject.layer)) == 0)
                return false;

            MeleeWeaponObject weapon = hitCollider.GetComponentInParent<MeleeWeaponObject>();
            if (weapon != null && weapon.Config != null)
            {
                tint = WeaponColor;
                prompt = $"[{grabKeyLabel}] {weapon.Config.WeaponName}";
                return true;
            }

            SheepObject sheep = hitCollider.GetComponentInParent<SheepObject>();
            if (sheep != null && !sheep.IsHeld)
            {
                tint = SheepColor;
                prompt = $"[{grabKeyLabel}] {GetAnimalLabel(sheep.Model.Type)}";
                return true;
            }

            return false;
        }

        private void SetVisual(Color color, float size, string prompt)
        {
            if (dotImage != null)
            {
                dotImage.color = color;
                dotImage.rectTransform.sizeDelta = new Vector2(size, size);
            }

            if (promptText == null)
                return;

            bool showPrompt = !isMinimalHud && !string.IsNullOrEmpty(prompt);
            promptText.gameObject.SetActive(showPrompt);
            if (showPrompt)
            {
                promptText.text = prompt;
                promptText.color = color;
            }
        }

        private void BuildUI(Transform hudParent, int playerIndex)
        {
            if (hudParent == null || rootRect != null)
                return;

            GameObject root = new GameObject($"Crosshair_P{playerIndex + 1}", typeof(RectTransform));
            rootRect = root.GetComponent<RectTransform>();
            rootRect.SetParent(hudParent, false);
            rootRect.pivot = new Vector2(0.5f, 0.5f);
            rootRect.sizeDelta = new Vector2(360f, 80f);

            GameObject dotGo = new GameObject("Dot", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform dotRect = dotGo.GetComponent<RectTransform>();
            dotRect.SetParent(rootRect, false);
            dotRect.sizeDelta = new Vector2(BaseDotSize, BaseDotSize);
            dotImage = dotGo.GetComponent<Image>();
            dotImage.color = DefaultColor;
            dotImage.raycastTarget = false;

            GameObject promptGo = new GameObject("ContextPrompt", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            RectTransform promptRect = promptGo.GetComponent<RectTransform>();
            promptRect.SetParent(rootRect, false);
            promptRect.anchoredPosition = new Vector2(0f, PromptOffsetY);
            promptRect.sizeDelta = new Vector2(360f, 34f);

            TextMeshProUGUI tmp = promptGo.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = 20f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            promptText = tmp;
            promptGo.SetActive(false);
            root.SetActive(isVisible && isActiveAndEnabled);
        }

        private static string GetAnimalLabel(SheepType type) => type switch
        {
            SheepType.Golden => "Coger oveja dorada",
            SheepType.ChargePlayerGoat => "Coger cabra",
            SheepType.ChargeSheepGoat => "Coger cabra",
            SheepType.ScreamerGoat => "Coger cabra gritona",
            _ => "Coger oveja"
        };

        private static string FormatKey(string keyName)
        {
            if (string.Equals(keyName, "Mouse0", System.StringComparison.OrdinalIgnoreCase))
                return "Clic Izq";
            if (string.Equals(keyName, "Mouse1", System.StringComparison.OrdinalIgnoreCase))
                return "Clic Der";
            if (string.Equals(keyName, "Mouse2", System.StringComparison.OrdinalIgnoreCase))
                return "Clic Cen";
            return string.IsNullOrWhiteSpace(keyName) ? "E" : keyName;
        }
    }
}
