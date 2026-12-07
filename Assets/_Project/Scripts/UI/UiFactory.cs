using System;
using UnityEngine;
using UnityEngine.UI;

namespace LifeAsMahasiswa.UI
{
    public class StatBarHandle
    {
        public RectTransform fillRect;
        public Text valueText;
        public string prefix;
    }

    public static class UiFactory
    {
        public static readonly Color CreamBg = new Color(0.99f, 0.96f, 0.91f, 0.98f);
        public static readonly Color CardBg = new Color(1.00f, 0.99f, 0.96f, 1.00f);
        public static readonly Color SoftCardBg = new Color(0.94f, 0.96f, 0.98f, 1.00f);
        public static readonly Color DarkInk = new Color(0.14f, 0.10f, 0.08f, 1.00f);
        public static readonly Color MutedInk = new Color(0.38f, 0.31f, 0.27f, 1.00f);
        public static readonly Color Terracotta = new Color(0.80f, 0.35f, 0.19f, 1.00f);
        public static readonly Color Teal = new Color(0.16f, 0.49f, 0.48f, 1.00f);
        public static readonly Color GreenBtn = new Color(0.15f, 0.56f, 0.30f, 1.00f);
        public static readonly Color Gold = new Color(0.86f, 0.62f, 0.15f, 1.00f);
        public static readonly Color DangerRed = new Color(0.78f, 0.21f, 0.21f, 1.00f);
        public static readonly Color SlateBtn = new Color(0.30f, 0.34f, 0.40f, 1.00f);

        private static Font _boldFont;
        private static Font _regFont;
        private static Sprite _cardSprite;
        private static Sprite _btnSprite;
        private static Sprite _pillSprite;
        private static Sprite _circleSprite;

        public static Font GetDefaultFont(bool bold = false)
        {
            if (bold)
            {
                if (_boldFont == null) _boldFont = Resources.Load<Font>("Fonts/PlusJakartaSans-Bold");
                if (_boldFont != null) return _boldFont;
            }
            if (_regFont == null) _regFont = Resources.Load<Font>("Fonts/PlusJakartaSans-Regular");
            if (_regFont != null) return _regFont;

            Font fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fallback == null) fallback = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return fallback;
        }

        private static Sprite LoadSlicedSprite(string resourcePath, ref Sprite cache, Vector4 border)
        {
            if (cache != null) return cache;
            cache = Resources.Load<Sprite>(resourcePath);
            if (cache == null)
            {
                Texture2D tex = Resources.Load<Texture2D>(resourcePath);
                if (tex != null)
                {
                    cache = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
                }
            }
            return cache;
        }

        public static Sprite GetCardSprite()
        {
            return LoadSlicedSprite("UI/ui_card_rounded", ref _cardSprite, new Vector4(28f, 28f, 28f, 28f));
        }

        public static Sprite GetButtonSprite()
        {
            return LoadSlicedSprite("UI/ui_btn_rounded", ref _btnSprite, new Vector4(24f, 24f, 24f, 24f));
        }

        public static Sprite GetPillSprite()
        {
            return LoadSlicedSprite("UI/ui_pill", ref _pillSprite, new Vector4(24f, 0f, 24f, 0f));
        }

        public static Sprite GetCircleSprite()
        {
            return LoadSlicedSprite("UI/ui_circle", ref _circleSprite, Vector4.zero);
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

        public static RectTransform CreatePanel(Transform parent, string name, Color bgColor, bool rounded = false, bool circle = false)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            if (circle)
            {
                Sprite cs = GetCircleSprite();
                if (cs != null) img.sprite = cs;
            }
            else if (rounded)
            {
                Sprite sp = GetCardSprite();
                if (sp != null)
                {
                    img.sprite = sp;
                    img.type = Image.Type.Sliced;
                }
            }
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
            t.font = GetDefaultFont(style == FontStyle.Bold);
            t.text = content;
            t.fontSize = fontSize;
            t.color = color;
            t.fontStyle = FontStyle.Normal;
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
            Sprite btnSp = GetButtonSprite();
            if (btnSp != null)
            {
                img.sprite = btnSp;
                img.type = Image.Type.Sliced;
            }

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
            trt.offsetMin = new Vector2(14f, 4f);
            trt.offsetMax = new Vector2(-14f, -4f);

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
            Sprite sp = GetButtonSprite();
            if (sp != null) { bg.sprite = sp; bg.type = Image.Type.Sliced; }

            InputField input = go.AddComponent<InputField>();

            Text ph = CreateText(go.transform, placeholderText, 24, new Color(0.55f, 0.50f, 0.45f), FontStyle.Italic, TextAnchor.MiddleLeft);
            ph.rectTransform.anchorMin = Vector2.zero;
            ph.rectTransform.anchorMax = Vector2.one;
            ph.rectTransform.offsetMin = new Vector2(18f, 4f);
            ph.rectTransform.offsetMax = new Vector2(-18f, -4f);

            Text tx = CreateText(go.transform, initialText, 24, DarkInk, FontStyle.Bold, TextAnchor.MiddleLeft);
            tx.supportRichText = false;
            tx.rectTransform.anchorMin = Vector2.zero;
            tx.rectTransform.anchorMax = Vector2.one;
            tx.rectTransform.offsetMin = new Vector2(18f, 4f);
            tx.rectTransform.offsetMax = new Vector2(-18f, -4f);

            input.placeholder = ph;
            input.textComponent = tx;
            input.text = initialText;
            return input;
        }

        public static StatBarHandle CreateStatBar(Transform parent, string label, Color fillColor, float width = 235f)
        {
            GameObject root = new GameObject("Stat_" + label);
            root.transform.SetParent(parent, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width, 36f);
            LayoutElement le = root.AddComponent<LayoutElement>();
            le.minWidth = width;
            le.preferredWidth = width;
            le.minHeight = 36f;
            le.preferredHeight = 36f;

            Image bg = root.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.06f, 0.05f, 0.78f);
            Sprite pill = GetPillSprite();
            if (pill != null) { bg.sprite = pill; bg.type = Image.Type.Sliced; }

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(root.transform, false);
            RectTransform fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(1f, 1f);
            fillRt.offsetMin = new Vector2(3f, 3f);
            fillRt.offsetMax = new Vector2(-3f, -3f);
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = fillColor;
            if (pill != null) { fillImg.sprite = pill; fillImg.type = Image.Type.Sliced; }

            Text txt = CreateText(root.transform, label + " 100%", 16, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            Stretch(txt.rectTransform);
            Shadow sh = txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.75f);
            sh.effectDistance = new Vector2(1f, -1f);

            return new StatBarHandle { fillRect = fillRt, valueText = txt, prefix = label };
        }

        public static void UpdateStatBar(StatBarHandle bar, float pct)
        {
            if (bar == null) return;
            float clamped = Mathf.Clamp01(pct / 100f);
            bar.fillRect.anchorMax = new Vector2(Mathf.Max(0.06f, clamped), 1f);
            bar.valueText.text = bar.prefix + " " + Mathf.RoundToInt(pct) + "%";
        }

        public static RectTransform CreateScrollView(Transform parent, out ScrollRect scrollRect, float spacing = 12f, int padding = 12)
        {
            GameObject root = new GameObject("ScrollView");
            root.transform.SetParent(parent, false);
            root.AddComponent<RectTransform>();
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
            RectTransform rt = CreatePanel(parent, "Card", bgColor, true);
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
