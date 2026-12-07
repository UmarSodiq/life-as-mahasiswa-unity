using System;
using UnityEngine;
using UnityEngine.UI;

namespace LifeAsMahasiswa.UI
{
    public static class UiFactory
    {
        public static readonly Color CreamBg = new Color(0.99f, 0.96f, 0.91f, 0.97f);
        public static readonly Color CardBg = new Color(1.00f, 0.99f, 0.96f, 1.00f);
        public static readonly Color SoftCardBg = new Color(0.94f, 0.96f, 0.97f, 1.00f);
        public static readonly Color DarkInk = new Color(0.14f, 0.10f, 0.08f, 1.00f);
        public static readonly Color MutedInk = new Color(0.38f, 0.31f, 0.27f, 1.00f);
        public static readonly Color Terracotta = new Color(0.78f, 0.35f, 0.20f, 1.00f);
        public static readonly Color Teal = new Color(0.17f, 0.48f, 0.47f, 1.00f);
        public static readonly Color GreenBtn = new Color(0.16f, 0.54f, 0.29f, 1.00f);
        public static readonly Color Gold = new Color(0.85f, 0.61f, 0.15f, 1.00f);
        public static readonly Color DangerRed = new Color(0.76f, 0.21f, 0.21f, 1.00f);
        public static readonly Color SlateBtn = new Color(0.32f, 0.35f, 0.40f, 1.00f);

        private static Font _cachedFont;

        public static Font GetDefaultFont()
        {
            if (_cachedFont != null) return _cachedFont;
            _cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_cachedFont == null) _cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return _cachedFont;
        }

        public static GameObject CreateCanvas(string name, int sortOrder, out RectTransform safeRoot)
        {
            GameObject go = new GameObject(name);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();

            GameObject safeGo = new GameObject("SafeAreaRoot");
            safeGo.transform.SetParent(go.transform, false);
            safeRoot = safeGo.AddComponent<RectTransform>();
            safeRoot.anchorMin = Vector2.zero;
            safeRoot.anchorMax = Vector2.one;
            safeRoot.offsetMin = Vector2.zero;
            safeRoot.offsetMax = Vector2.zero;
            safeGo.AddComponent<SafeAreaHandler>();
            return go;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color bgColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            return rt;
        }

        public static Text CreateText(
            Transform parent,
            string content,
            int fontSize,
            Color color,
            FontStyle style = FontStyle.Normal,
            TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            GameObject go = new GameObject("Txt");
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            Text t = go.AddComponent<Text>();
            t.font = GetDefaultFont();
            t.text = content;
            t.fontSize = fontSize;
            t.color = color;
            t.fontStyle = style;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true;
            return t;
        }

        public static Button CreateButton(
            Transform parent,
            string label,
            Color bgColor,
            Color textColor,
            int fontSize,
            Action onClick,
            float height = 56f,
            float width = -1f)
        {
            GameObject go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width > 0 ? width : 200f, height);

            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            if (width > 0)
            {
                le.minWidth = width;
                le.preferredWidth = width;
            }

            Image img = go.AddComponent<Image>();
            img.color = bgColor;

            Button btn = go.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.65f);
            btn.colors = cb;

            if (onClick != null) btn.onClick.AddListener(() => onClick());

            Text txt = CreateText(go.transform, label, fontSize, textColor, FontStyle.Bold, TextAnchor.MiddleCenter);
            RectTransform trt = txt.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(12f, 4f);
            trt.offsetMax = new Vector2(-12f, -4f);

            return btn;
        }

        public static InputField CreateInputField(Transform parent, string placeholderText, string initialText, float height = 62f)
        {
            GameObject go = new GameObject("InputField");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(400f, height);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;

            Image bg = go.AddComponent<Image>();
            bg.color = Color.white;

            InputField input = go.AddComponent<InputField>();

            Text ph = CreateText(go.transform, placeholderText, 24, new Color(0.55f, 0.50f, 0.45f), FontStyle.Italic, TextAnchor.MiddleLeft);
            ph.rectTransform.anchorMin = Vector2.zero;
            ph.rectTransform.anchorMax = Vector2.one;
            ph.rectTransform.offsetMin = new Vector2(16f, 4f);
            ph.rectTransform.offsetMax = new Vector2(-16f, -4f);

            Text tx = CreateText(go.transform, initialText, 24, DarkInk, FontStyle.Bold, TextAnchor.MiddleLeft);
            tx.supportRichText = false;
            tx.rectTransform.anchorMin = Vector2.zero;
            tx.rectTransform.anchorMax = Vector2.one;
            tx.rectTransform.offsetMin = new Vector2(16f, 4f);
            tx.rectTransform.offsetMax = new Vector2(-16f, -4f);

            input.placeholder = ph;
            input.textComponent = tx;
            input.text = initialText;
            return input;
        }

        public static RectTransform CreateScrollView(Transform parent, out ScrollRect scrollRect, float spacing = 12f, int padding = 12)
        {
            GameObject root = new GameObject("ScrollView");
            root.transform.SetParent(parent, false);
            RectTransform rootRt = root.AddComponent<RectTransform>();
            LayoutElement le = root.AddComponent<LayoutElement>();
            le.flexibleHeight = 1f;
            le.flexibleWidth = 1f;

            scrollRect = root.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.scrollSensitivity = 30f;

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(root.transform, false);
            RectTransform vpRt = viewport.AddComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = Vector2.zero;
            vpRt.offsetMax = Vector2.zero;
            Image vpImg = viewport.AddComponent<Image>();
            vpImg.color = new Color(1f, 1f, 1f, 0.02f);
            Mask mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform cRt = content.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(0.5f, 1f);
            cRt.offsetMin = Vector2.zero;
            cRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = new RectOffset(padding, padding, padding, padding);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = vpRt;
            scrollRect.content = cRt;
            return cRt;
        }

        public static RectTransform CreateCard(Transform parent, Color bgColor, float spacing = 8f, int padding = 16)
        {
            RectTransform rt = CreatePanel(parent, "Card", bgColor);
            VerticalLayoutGroup vlg = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = new RectOffset(padding, padding, padding, padding);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = rt.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return rt;
        }

        public static RectTransform CreateRow(Transform parent, float spacing = 10f)
        {
            GameObject go = new GameObject("Row");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            HorizontalLayoutGroup hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = spacing;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            return rt;
        }

        public static void Stretch(RectTransform rt, float pad = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        public static void ClearChildren(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(t.GetChild(i).gameObject);
            }
        }
    }
}
