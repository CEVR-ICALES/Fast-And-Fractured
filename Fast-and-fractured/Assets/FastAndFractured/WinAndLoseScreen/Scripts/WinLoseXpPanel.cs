using FastAndFractured.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FastAndFractured
{
    public static class WinLoseXpPanel
    {
        private const string PANEL_NAME = "XpPanel";
        private const float WIDTH = 760f;
        private const float MARGIN = 30f;
        private static readonly Color PANEL_COLOR = new Color(0f, 0f, 0f, 0.68f);

        public static void Show(Transform screen, PlayerProgression.Award award, TMP_FontAsset font)
        {
            Hide(screen);
            var panel = new GameObject(PANEL_NAME, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(screen, false);
            var rect = (RectTransform)panel.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.anchoredPosition = new Vector2(-MARGIN, -MARGIN);
            rect.sizeDelta = new Vector2(WIDTH, 0f);
            var background = panel.GetComponent<Image>();
            background.color = PANEL_COLOR;
            background.raycastTarget = false;

            var column = panel.AddComponent<VerticalLayoutGroup>();
            column.padding = new RectOffset(16, 16, 12, 12);
            column.childControlWidth = column.childControlHeight = true;
            column.childForceExpandWidth = true;
            column.childForceExpandHeight = false;
            panel.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            XpGainBar.Create(panel.transform, award, font);
        }

        public static void Hide(Transform screen)
        {
            Transform old = screen.Find(PANEL_NAME);
            if (old != null) Object.Destroy(old.gameObject);
        }
    }
}
