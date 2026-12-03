using UnityEngine;
using UnityEngine.UI;

namespace BIGICO
{
    public class BibggQuickControlsHUD : MonoBehaviour
    {
        public BibggCharacterVariantSwitcher styleSwitcher;

        private Button styleBtn;
        private Text styleBtnText;

        private void Start()
        {
            if (styleSwitcher == null)
            {
                styleSwitcher = FindFirstObjectByType<BibggCharacterVariantSwitcher>();
            }
            BuildStyleButton();
        }

        private void BuildStyleButton()
        {
            GameObject existing = GameObject.Find("BIGICO_Style_HUD");
            if (existing != null)
            {
                Destroy(existing);
            }

            GameObject canvasObj = new GameObject("BIGICO_Style_HUD");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 55;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject btnObj = new GameObject("Btn_Style_Switch");
            btnObj.transform.SetParent(canvasObj.transform, false);

            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-36f, -32f);
            rt.sizeDelta = new Vector2(210f, 58f);

            Image img = btnObj.AddComponent<Image>();
            img.color = new Color(0.96f, 0.52f, 0.08f, 0.92f);

            styleBtn = btnObj.AddComponent<Button>();
            styleBtn.onClick.AddListener(() =>
            {
                if (styleSwitcher != null)
                {
                    styleSwitcher.CycleStyle();
                    RefreshButtonText();
                }
            });

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform txtRt = txtObj.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;

            styleBtnText = txtObj.AddComponent<Text>();
            styleBtnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            styleBtnText.fontSize = 20;
            styleBtnText.fontStyle = FontStyle.Bold;
            styleBtnText.alignment = TextAnchor.MiddleCenter;
            styleBtnText.color = Color.white;

            RefreshButtonText();
        }

        private void RefreshButtonText()
        {
            if (styleBtnText != null && styleSwitcher != null)
            {
                styleBtnText.text = $"STYLE: {styleSwitcher.activeStyle}";
            }
        }
    }
}
