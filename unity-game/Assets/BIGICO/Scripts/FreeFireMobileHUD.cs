using UnityEngine;
using UnityEngine.UI;

namespace BIGICO
{
    public class FreeFireMobileHUD : MonoBehaviour
    {
        public FreeFirePlayerController player;
        public FreeFireCamera ffCamera;
        public VirtualJoystick joystick;
        public LookPad lookPad;

        private Text stateLabel;
        private Button sprintBtn;
        private Button jumpBtn;
        private Button crouchBtn;
        private Button aimBtn;
        private bool aimToggled;

        private void Start()
        {
            ResolveReferences();
            BuildRuntimeHUD();
        }

        private void ResolveReferences()
        {
            if (player == null)
            {
                player = FindFirstObjectByType<FreeFirePlayerController>();
            }
            if (ffCamera == null)
            {
                ffCamera = FindFirstObjectByType<FreeFireCamera>();
            }
            if (joystick == null)
            {
                joystick = FindFirstObjectByType<VirtualJoystick>();
            }
            if (lookPad == null)
            {
                lookPad = FindFirstObjectByType<LookPad>();
            }

            if (player != null && joystick != null && player.moveJoystick == null)
            {
                player.moveJoystick = joystick;
            }
            if (ffCamera != null && lookPad != null && ffCamera.lookPad == null)
            {
                ffCamera.lookPad = lookPad;
            }
        }

        private void BuildRuntimeHUD()
        {
            GameObject canvasObj = new GameObject("BIGICO_FreeFire_HUD");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            // Top status badge
            GameObject badge = new GameObject("Status_Badge");
            badge.transform.SetParent(canvasObj.transform, false);
            RectTransform badgeRt = badge.AddComponent<RectTransform>();
            badgeRt.anchorMin = new Vector2(0.5f, 1f);
            badgeRt.anchorMax = new Vector2(0.5f, 1f);
            badgeRt.pivot = new Vector2(0.5f, 1f);
            badgeRt.anchoredPosition = new Vector2(0f, -24f);
            badgeRt.sizeDelta = new Vector2(420f, 54f);

            Image badgeBg = badge.AddComponent<Image>();
            badgeBg.color = new Color(0.08f, 0.11f, 0.16f, 0.72f);

            GameObject textObj = new GameObject("Status_Text");
            textObj.transform.SetParent(badge.transform, false);
            RectTransform textRt = textObj.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            stateLabel = textObj.AddComponent<Text>();
            stateLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            stateLabel.fontSize = 24;
            stateLabel.alignment = TextAnchor.MiddleCenter;
            stateLabel.color = Color.white;
            stateLabel.text = "Mode: Ready";

            // Action Buttons (Bottom-Right)
            jumpBtn = CreateActionButton(canvasObj.transform, "Btn_Jump", "JUMP", new Vector2(-130f, 240f), new Color(0.16f, 0.62f, 0.95f, 0.88f), () =>
            {
                if (player != null) player.Jump();
            });

            crouchBtn = CreateActionButton(canvasObj.transform, "Btn_Crouch", "CROUCH", new Vector2(-265f, 130f), new Color(0.92f, 0.62f, 0.14f, 0.88f), () =>
            {
                if (player != null) player.ToggleCrouch();
            });

            sprintBtn = CreateActionButton(canvasObj.transform, "Btn_Sprint", "RUN", new Vector2(-130f, 110f), new Color(0.18f, 0.78f, 0.36f, 0.88f), () =>
            {
                if (player != null) player.ToggleSprint();
            });

            aimBtn = CreateActionButton(canvasObj.transform, "Btn_Aim", "AIM", new Vector2(-270f, 250f), new Color(0.86f, 0.26f, 0.24f, 0.88f), () =>
            {
                aimToggled = !aimToggled;
                if (ffCamera != null) ffCamera.SetAiming(aimToggled);
            });
        }

        private Button CreateActionButton(Transform parent, string name, string label, Vector2 anchoredPos, Color bgColor, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);

            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(110f, 110f);

            Image img = btnObj.AddComponent<Image>();
            img.color = bgColor;

            Button btn = btnObj.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform txtRt = txtObj.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;

            Text txt = txtObj.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 22;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.text = label;

            return btn;
        }

        private void Update()
        {
            if (player != null && stateLabel != null)
            {
                string aimTag = aimToggled ? " | AIM" : "";
                stateLabel.text = $"BIGICO BR | {player.CurrentState}{aimTag}";
            }
        }
    }
}
