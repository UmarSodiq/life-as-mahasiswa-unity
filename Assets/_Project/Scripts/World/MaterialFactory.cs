using System.Collections.Generic;
using UnityEngine;

namespace LifeAsMahasiswa.World
{
    public static class MaterialFactory
    {
        private static readonly Dictionary<string, Material> _cache = new Dictionary<string, Material>();
        private static Shader _litShader;
        private static Shader _unlitShader;

        public static Color Hex(int hex)
        {
            float r = ((hex >> 16) & 0xFF) / 255f;
            float g = ((hex >> 8) & 0xFF) / 255f;
            float b = (hex & 0xFF) / 255f;
            return new Color(r, g, b, 1f);
        }

        private static Shader GetLitShader()
        {
            if (_litShader != null) return _litShader;
            _litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (_litShader == null) _litShader = Shader.Find("Standard");
            if (_litShader == null) _litShader = Shader.Find("Sprites/Default");
            return _litShader;
        }

        private static Shader GetUnlitShader()
        {
            if (_unlitShader != null) return _unlitShader;
            _unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (_unlitShader == null) _unlitShader = Shader.Find("Unlit/Color");
            if (_unlitShader == null) _unlitShader = GetLitShader();
            return _unlitShader;
        }

        public static Material GetLit(int hexColor, float smoothness = 0.2f, float metallic = 0.04f)
        {
            string key = "lit_" + hexColor.ToString("X6") + "_" + smoothness.ToString("0.00");
            if (_cache.TryGetValue(key, out Material cached) && cached != null) return cached;

            Material mat = new Material(GetLitShader());
            Color col = Hex(hexColor);
            mat.color = col;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            _cache[key] = mat;
            return mat;
        }

        public static Material GetTransparent(int hexColor, float alpha)
        {
            string key = "trans_" + hexColor.ToString("X6") + "_" + alpha.ToString("0.00");
            if (_cache.TryGetValue(key, out Material cached) && cached != null) return cached;

            Material mat = new Material(GetLitShader());
            Color col = Hex(hexColor);
            col.a = alpha;
            mat.color = col;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);

            // URP transparent setup
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = 3000;
            }
            else
            {
                // Built-in Standard transparent setup
                mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }

            _cache[key] = mat;
            return mat;
        }

        public static Material GetUnlit(int hexColor)
        {
            string key = "unlit_" + hexColor.ToString("X6");
            if (_cache.TryGetValue(key, out Material cached) && cached != null) return cached;

            Material mat = new Material(GetUnlitShader());
            Color col = Hex(hexColor);
            mat.color = col;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            _cache[key] = mat;
            return mat;
        }

        public static GameObject CreateBox(
            Transform parent,
            string name,
            Vector3 localPos,
            Vector3 size,
            int hexColor,
            float smoothness = 0.18f,
            bool removeCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            if (removeCollider)
            {
                Collider col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            Renderer r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = GetLit(hexColor, smoothness);
            return go;
        }

        public static GameObject CreateCylinder(
            Transform parent,
            string name,
            Vector3 localPos,
            Vector3 scale,
            int hexColor,
            float smoothness = 0.25f,
            bool transparent = false,
            float alpha = 1f)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = transparent ? GetTransparent(hexColor, alpha) : GetLit(hexColor, smoothness);
            }
            return go;
        }

        public static GameObject CreateSignboard(
            Transform parent,
            string name,
            Vector3 localPos,
            float width,
            float height,
            string title,
            string subtitle,
            int bgHex,
            int accentHex,
            int textHex = 0xFFFFFF,
            float rotY = 0f)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

            CreateBox(root.transform, "Frame", Vector3.zero, new Vector3(width + 0.08f, height + 0.08f, 0.05f), accentHex, 0.25f);
            CreateBox(root.transform, "Board", new Vector3(0f, 0f, 0.02f), new Vector3(width, height, 0.04f), bgHex, 0.2f);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject titleGo = new GameObject("TitleText");
            titleGo.transform.SetParent(root.transform, false);
            titleGo.transform.localPosition = new Vector3(0f, height * 0.16f, 0.055f);
            titleGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMesh tmTitle = titleGo.AddComponent<TextMesh>();
            tmTitle.text = title;
            tmTitle.alignment = TextAlignment.Center;
            tmTitle.anchor = TextAnchor.MiddleCenter;
            tmTitle.fontSize = 44;
            tmTitle.characterSize = 0.045f * Mathf.Clamp(width / 3.5f, 0.55f, 1.25f);
            tmTitle.fontStyle = FontStyle.Bold;
            tmTitle.color = Hex(textHex);
            if (font != null) tmTitle.font = font;

            GameObject subGo = new GameObject("SubText");
            subGo.transform.SetParent(root.transform, false);
            subGo.transform.localPosition = new Vector3(0f, -height * 0.22f, 0.055f);
            subGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMesh tmSub = subGo.AddComponent<TextMesh>();
            tmSub.text = subtitle;
            tmSub.alignment = TextAlignment.Center;
            tmSub.anchor = TextAnchor.MiddleCenter;
            tmSub.fontSize = 30;
            tmSub.characterSize = 0.035f * Mathf.Clamp(width / 3.5f, 0.55f, 1.25f);
            tmSub.color = Hex(accentHex);
            if (font != null) tmSub.font = font;

            return root;
        }
    }
}
