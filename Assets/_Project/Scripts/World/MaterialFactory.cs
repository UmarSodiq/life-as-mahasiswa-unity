using System.Collections.Generic;
using UnityEngine;

namespace LifeAsMahasiswa.World
{
    public static class MaterialFactory
    {
        private static readonly Dictionary<string, Material> _cache = new Dictionary<string, Material>();
        private static readonly Dictionary<string, Texture2D> _texCache = new Dictionary<string, Texture2D>();
        private static Shader _litShader;
        private static Shader _unlitColorShader;
        private static Shader _unlitTexShader;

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
            _litShader = Shader.Find("Standard");
            if (_litShader == null) _litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (_litShader == null) _litShader = Shader.Find("Sprites/Default");
            return _litShader;
        }

        private static Shader GetUnlitColorShader()
        {
            if (_unlitColorShader != null) return _unlitColorShader;
            _unlitColorShader = Shader.Find("Unlit/Color");
            if (_unlitColorShader == null) _unlitColorShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (_unlitColorShader == null) _unlitColorShader = GetLitShader();
            return _unlitColorShader;
        }

        private static Shader GetUnlitTextureShader()
        {
            if (_unlitTexShader != null) return _unlitTexShader;
            _unlitTexShader = Shader.Find("Unlit/Texture");
            if (_unlitTexShader == null) _unlitTexShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (_unlitTexShader == null) _unlitTexShader = GetLitShader();
            return _unlitTexShader;
        }

        public static Texture2D LoadTexture(string resourcePath)
        {
            if (_texCache.TryGetValue(resourcePath, out Texture2D cached)) return cached;
            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            _texCache[resourcePath] = tex;
            return tex;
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

        public static Material GetTexturedLit(string textureResourcePath, Vector2 tiling, int tintHex = 0xFFFFFF, float smoothness = 0.14f, float bumpScale = 0.85f)
        {
            string key = "texlit_" + textureResourcePath + "_" + tiling.x.ToString("0.##") + "x" + tiling.y.ToString("0.##") + "_" + tintHex.ToString("X6");
            if (_cache.TryGetValue(key, out Material cached) && cached != null) return cached;

            Texture2D tex = LoadTexture(textureResourcePath);
            if (tex == null) return GetLit(tintHex, smoothness);

            tex.wrapMode = TextureWrapMode.Repeat;
            Material mat = new Material(GetLitShader());
            Color col = Hex(tintHex);
            mat.color = col;
            mat.mainTexture = tex;
            mat.mainTextureScale = tiling;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", tiling);
            }

            // Bind matching PBR Normal Map automatically if present
            Texture2D normalTex = LoadTexture(textureResourcePath + "_normal");
            if (normalTex != null && mat.HasProperty("_BumpMap"))
            {
                normalTex.wrapMode = TextureWrapMode.Repeat;
                mat.SetTexture("_BumpMap", normalTex);
                mat.SetTextureScale("_BumpMap", tiling);
                if (mat.HasProperty("_BumpScale")) mat.SetFloat("_BumpScale", bumpScale);
                mat.EnableKeyword("_NORMALMAP");
            }

            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.02f);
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

            Material mat = new Material(GetUnlitColorShader());
            Color col = Hex(hexColor);
            mat.color = col;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            _cache[key] = mat;
            return mat;
        }

        public static Material GetUnlitTexture(string resourcePath)
        {
            string key = "unlittex_" + resourcePath;
            if (_cache.TryGetValue(key, out Material cached) && cached != null) return cached;

            Texture2D tex = LoadTexture(resourcePath);
            if (tex == null) return GetUnlit(0xFFFFFF);

            tex.wrapMode = TextureWrapMode.Clamp;
            Material mat = new Material(GetUnlitTextureShader());
            mat.mainTexture = tex;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            _cache[key] = mat;
            return mat;
        }

        public static GameObject CreateBox(
            Transform parent,
            string name,
            Vector3 localPos,
            Vector3 size,
            int hexColor,
            float smoothness = 0.16f,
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

        public static GameObject CreateTexturedBox(
            Transform parent,
            string name,
            Vector3 localPos,
            Vector3 size,
            string texturePath,
            Vector2 tiling,
            int tintHex = 0xFFFFFF,
            float smoothness = 0.14f,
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
            if (r != null) r.sharedMaterial = GetTexturedLit(texturePath, tiling, tintHex, smoothness);
            return go;
        }

        public static GameObject CreateCylinder(
            Transform parent,
            string name,
            Vector3 localPos,
            Vector3 scale,
            int hexColor,
            float smoothness = 0.22f,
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

        public static GameObject CreateSignboardImage(
            Transform parent,
            string name,
            Vector3 localPos,
            float width,
            float height,
            string signResourceName,
            int frameHex = 0xD99B26,
            float rotY = 0f)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

            CreateBox(root.transform, "Frame", Vector3.zero, new Vector3(width + 0.10f, height + 0.10f, 0.07f), frameHex, 0.25f);

            GameObject face = GameObject.CreatePrimitive(PrimitiveType.Quad);
            face.name = "Face";
            face.transform.SetParent(root.transform, false);
            face.transform.localPosition = new Vector3(0f, 0f, 0.042f);
            face.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            face.transform.localScale = new Vector3(width, height, 1f);
            Collider col = face.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
            Renderer r = face.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = GetUnlitTexture("Signs/" + signResourceName);
            return root;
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
            CreateBox(root.transform, "Board", new Vector3(0f, 0f, 0.015f), new Vector3(width, height, 0.04f), bgHex, 0.18f);

            Font font = Resources.Load<Font>("Fonts/PlusJakartaSans-Bold");
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject titleGo = new GameObject("TitleText");
            titleGo.transform.SetParent(root.transform, false);
            titleGo.transform.localPosition = new Vector3(0f, height * 0.17f, 0.048f);
            titleGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMesh tmTitle = titleGo.AddComponent<TextMesh>();
            tmTitle.text = title;
            tmTitle.alignment = TextAlignment.Center;
            tmTitle.anchor = TextAnchor.MiddleCenter;
            tmTitle.fontSize = 48;
            tmTitle.characterSize = 0.038f * Mathf.Clamp(width / 3.5f, 0.55f, 1.25f);
            tmTitle.fontStyle = FontStyle.Bold;
            tmTitle.color = Hex(textHex);
            if (font != null)
            {
                tmTitle.font = font;
                MeshRenderer mrTitle = titleGo.GetComponent<MeshRenderer>();
                if (mrTitle != null && font.material != null) mrTitle.sharedMaterial = font.material;
            }

            GameObject subGo = new GameObject("SubText");
            subGo.transform.SetParent(root.transform, false);
            subGo.transform.localPosition = new Vector3(0f, -height * 0.21f, 0.048f);
            subGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMesh tmSub = subGo.AddComponent<TextMesh>();
            tmSub.text = subtitle;
            tmSub.alignment = TextAlignment.Center;
            tmSub.anchor = TextAnchor.MiddleCenter;
            tmSub.fontSize = 32;
            tmSub.characterSize = 0.029f * Mathf.Clamp(width / 3.5f, 0.55f, 1.25f);
            tmSub.color = Hex(accentHex);
            if (font != null)
            {
                tmSub.font = font;
                MeshRenderer mrSub = subGo.GetComponent<MeshRenderer>();
                if (mrSub != null && font.material != null) mrSub.sharedMaterial = font.material;
            }

            return root;
        }
    }
}
