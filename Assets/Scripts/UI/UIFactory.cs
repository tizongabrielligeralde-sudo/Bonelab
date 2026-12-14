using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VRHandGame
{
    /// <summary>Tiny helpers to build uGUI controls from code (no prefabs/sprites needed).</summary>
    public static class UIFactory
    {
        static Font font;
        public static Font DefaultFont
        {
            get
            {
                if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);
                return font;
            }
        }

        public static readonly Color Panel = new Color(0.05f, 0.06f, 0.09f, 0.94f);
        public static readonly Color Button = new Color(0.18f, 0.2f, 0.27f, 1f);
        public static readonly Color Accent = new Color(0.2f, 0.6f, 1f, 1f);
        public static readonly Color Selected = new Color(1f, 0.82f, 0.25f, 1f);

        public static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static void Stretch(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }

        public static Text MakeText(Transform parent, string text, int size, TextAnchor anchor, Color? color = null)
        {
            var rt = NewRect("Text", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = DefaultFont; t.text = text; t.fontSize = size; t.alignment = anchor;
            t.color = color ?? Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Image MakeImage(Transform parent, Color c, string name = "Image")
        {
            var rt = NewRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = c;
            return img;
        }

        public static void SetColors(Selectable sel)
        {
            var cb = sel.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.85f, 0.9f, 1f);
            cb.selectedColor = Selected;
            cb.pressedColor = new Color(0.7f, 0.7f, 0.7f);
            cb.colorMultiplier = 1f; cb.fadeDuration = 0.05f;
            sel.colors = cb;
        }

        public static Button MakeButton(Transform parent, string label, UnityAction onClick, out Text text, int fontSize = 28)
        {
            var img = MakeImage(parent, Button, "Button");
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            SetColors(btn);
            text = MakeText(img.transform, label, fontSize, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, 10, 0, 10, 0);
            if (onClick != null) btn.onClick.AddListener(onClick);
            return btn;
        }

        public static Slider MakeSlider(Transform parent)
        {
            var root = NewRect("Slider", parent);
            var slider = root.gameObject.AddComponent<Slider>();

            var bg = NewRect("Background", root);
            bg.anchorMin = new Vector2(0, 0.25f); bg.anchorMax = new Vector2(1, 0.75f); bg.offsetMin = bg.offsetMax = Vector2.zero;
            bg.gameObject.AddComponent<Image>().color = new Color(0.25f, 0.27f, 0.33f);

            var fillArea = NewRect("Fill Area", root);
            fillArea.anchorMin = new Vector2(0, 0.25f); fillArea.anchorMax = new Vector2(1, 0.75f);
            fillArea.offsetMin = new Vector2(5, 0); fillArea.offsetMax = new Vector2(-15, 0);
            var fill = NewRect("Fill", fillArea);
            fill.sizeDelta = new Vector2(10, 0);
            fill.gameObject.AddComponent<Image>().color = Accent;

            var handleArea = NewRect("Handle Slide Area", root);
            handleArea.anchorMin = Vector2.zero; handleArea.anchorMax = Vector2.one;
            handleArea.offsetMin = new Vector2(10, 0); handleArea.offsetMax = new Vector2(-10, 0);
            var handle = NewRect("Handle", handleArea);
            handle.sizeDelta = new Vector2(26, 0);
            var handleImg = handle.gameObject.AddComponent<Image>();

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            SetColors(slider);
            return slider;
        }
    }
}
