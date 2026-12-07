#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using LifeAsMahasiswa.Core;
using LifeAsMahasiswa.World;

namespace LifeAsMahasiswa.Editor
{
    public static class LifeAsMahasiswaEditorTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/MainGame.unity";
        private const string ArtModelsRoot = "Assets/_Project/Art/Models";
        private const string GeneratedPrefabsRoot = "Assets/_Project/Generated/Prefabs";
        private const string GeneratedMatsRoot = "Assets/_Project/Generated/Materials";
        private const string RegistryAssetPath = "Assets/Resources/ModelRegistry.asset";

        [MenuItem("Life as Mahasiswa/1. Setup Main Scene & Android Settings")]
        public static void SetupMainSceneAndAndroid()
        {
            ConfigureVisualAssetsForBuild();
            EnsureSceneAndSettings(true);
            AssetDatabase.Refresh();
            Debug.Log("[Life as Mahasiswa] Scene MainGame.unity, baked 3D prefabs & pengaturan Android (IL2CPP + ARM64 + AAB) siap!");
        }

        [MenuItem("Life as Mahasiswa/2. Build Android AAB (Play Store)")]
        public static void BuildAndroidAAB()
        {
            ConfigureVisualAssetsForBuild();
            EnsureSceneAndSettings(true);
            RunAndroidBuild("Builds/Android/LifeAsMahasiswa.aab");
        }

        [MenuItem("Life as Mahasiswa/3. Build Android APK (Test HP)")]
        public static void BuildAndroidAPK()
        {
            ConfigureVisualAssetsForBuild();
            EnsureSceneAndSettings(false);
            RunAndroidBuild("Builds/Android/LifeAsMahasiswa.apk");
        }

        /// <summary>
        /// Pre-export hook for Unity Build Automation (cloud.unity.com).
        /// </summary>
        public static void PreExportSetup()
        {
            ConfigureVisualAssetsForBuild();
            EnsureSceneAndSettings(EditorUserBuildSettings.buildAppBundle);
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// Headless entry point for GitHub Actions (game-ci/unity-builder).
        /// </summary>
        public static void BuildFromCloudCI()
        {
            try
            {
                string buildPath = GetArg("-customBuildPath");
                string buildName = GetArg("-customBuildName");
                bool hasAabFlag = HasArg("-androidAppBundle");
                bool isAab = hasAabFlag || (!string.IsNullOrEmpty(buildPath) && buildPath.EndsWith(".aab", StringComparison.OrdinalIgnoreCase));

                if (string.IsNullOrEmpty(buildPath))
                {
                    string file = string.IsNullOrEmpty(buildName) ? "LifeAsMahasiswa" : buildName;
                    buildPath = "build/Android/" + file + (isAab ? ".aab" : ".apk");
                }
                else if (!buildPath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase) && !buildPath.EndsWith(".aab", StringComparison.OrdinalIgnoreCase))
                {
                    string file = string.IsNullOrEmpty(buildName) ? "LifeAsMahasiswa" : buildName;
                    buildPath = Path.Combine(buildPath, file + (isAab ? ".aab" : ".apk"));
                }

                ConfigureVisualAssetsForBuild();
                EnsureSceneAndSettings(isAab);
                ConfigureKeystoreFromEnv();
                AssetDatabase.SaveAssets();

                if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                {
                    EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                }

                string dir = Path.GetDirectoryName(buildPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // Clear stale Android PlayerDataCache before invoking BuildPlayer to prevent m_LockCount / unity_builtin_extra write errors
                string playerDataCache = "Library/PlayerDataCache/Android";
                if (Directory.Exists(playerDataCache))
                {
                    try { Directory.Delete(playerDataCache, true); } catch { }
                }

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new string[] { ScenePath },
                    locationPathName = buildPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                if (report.summary.result != BuildResult.Succeeded)
                {
                    LogReportErrors(report);
                    WriteDiagnosticLine("BUILD PLAYER FAILED: " + report.summary.result + " (totalErrors=" + report.summary.totalErrors + ")");
                    Debug.LogError("[Life as Mahasiswa] Cloud CI build failed: " + report.summary.result);
                    EditorApplication.Exit(1);
                    return;
                }

                WriteDiagnosticLine("BUILD PLAYER SUCCEEDED: " + buildPath + " (" + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB)");
                Debug.Log("[Life as Mahasiswa] Cloud CI build SUCCEEDED: " + buildPath + " (" + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB)");
                EditorApplication.Exit(0);
            }
            catch (Exception ex)
            {
                WriteDiagnosticLine("FATAL EXCEPTION: " + ex);
                Debug.LogException(ex);
                EditorApplication.Exit(1);
            }
        }

        private static void WriteDiagnosticLine(string line)
        {
            try
            {
                string diagDir = "build/Diagnostics";
                if (!Directory.Exists(diagDir)) Directory.CreateDirectory(diagDir);
                File.AppendAllText(Path.Combine(diagDir, "ModelBakerReport.txt"), line + "\n");
            }
            catch { }
        }

        private static void EnsureAssetFolder(string assetFolderPath)
        {
            if (string.IsNullOrEmpty(assetFolderPath)) return;
            string norm = assetFolderPath.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(norm)) return;

            string[] parts = norm.Split('/');
            if (parts.Length < 2 || !string.Equals(parts[0], "Assets", StringComparison.OrdinalIgnoreCase)) return;

            string current = "Assets";
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }

        private static void ConfigureVisualAssetsForBuild()
        {
            try
            {
                if (File.Exists("build/Diagnostics/ModelBakerReport.txt")) File.Delete("build/Diagnostics/ModelBakerReport.txt");
            }
            catch { }

            WriteDiagnosticLine("=== Life as Mahasiswa Model Baker Diagnostics ===");
            WriteDiagnosticLine("Unity: " + Application.unityVersion + " | Platform: " + EditorUserBuildSettings.activeBuildTarget);

            ConfigureSpritesInFolder("Assets/Resources/UI");
            ConfigureTexturesInFolder("Assets/Resources/Textures", TextureWrapMode.Repeat);
            ConfigureTexturesInFolder("Assets/Resources/Signs", TextureWrapMode.Clamp);
            IncludeRuntimeShaders();
            EnsureReferenceMaterials();
            BakeGlbModelsToNativePrefabsAndRegistry();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// Converts every glTFast-imported .glb under Assets/_Project/Art/Models into a native Unity .prefab
        /// using native Standard shader .mat assets and registers them directly into Assets/Resources/ModelRegistry.asset.
        /// Guarantees zero Resources.Load failures, zero pink shaders, and fails the build loudly if models fail to bake.
        /// </summary>
        private static void BakeGlbModelsToNativePrefabsAndRegistry()
        {
            if (!Directory.Exists(ArtModelsRoot))
            {
                throw new Exception("[Life as Mahasiswa] FATAL: Art models folder missing: " + ArtModelsRoot);
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            EnsureAssetFolder("Assets/_Project/Generated");
            EnsureAssetFolder(GeneratedPrefabsRoot);
            EnsureAssetFolder(GeneratedMatsRoot);
            EnsureAssetFolder("Assets/Resources");

            Shader stdShader = Shader.Find("Standard");
            if (stdShader == null)
            {
                throw new Exception("[Life as Mahasiswa] FATAL: Unity Standard shader not found!");
            }

            string[] glbFiles = Directory.GetFiles(ArtModelsRoot, "*.glb", SearchOption.AllDirectories);
            Array.Sort(glbFiles, StringComparer.OrdinalIgnoreCase);
            WriteDiagnosticLine("Found .glb files: " + glbFiles.Length);

            ModelRegistry registry = AssetDatabase.LoadAssetAtPath<ModelRegistry>(RegistryAssetPath);
            if (registry == null)
            {
                registry = ScriptableObject.CreateInstance<ModelRegistry>();
                AssetDatabase.CreateAsset(registry, RegistryAssetPath);
            }
            if (registry.entries == null) registry.entries = new List<ModelRegistryEntry>();
            registry.entries.Clear();

            Dictionary<string, Material> convertedMatCache = new Dictionary<string, Material>();
            int bakedCount = 0;
            int failedCount = 0;
            int totalRenderers = 0;

            for (int i = 0; i < glbFiles.Length; i++)
            {
                string assetPath = glbFiles[i].Replace('\\', '/');
                int idx = assetPath.IndexOf(ArtModelsRoot, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0) assetPath = assetPath.Substring(idx);

                string relKey = assetPath.Substring(ArtModelsRoot.Length + 1);
                if (relKey.EndsWith(".glb", StringComparison.OrdinalIgnoreCase))
                {
                    relKey = relKey.Substring(0, relKey.Length - 4);
                }

                GameObject srcGo = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                if (srcGo == null)
                {
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                    srcGo = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                }

                if (srcGo == null)
                {
                    UnityEngine.Object[] allSubs = AssetDatabase.LoadAllAssetsAtPath(assetPath);
                    if (allSubs != null)
                    {
                        for (int s = 0; s < allSubs.Length; s++)
                        {
                            if (allSubs[s] is GameObject subGo && subGo.transform.parent == null)
                            {
                                srcGo = subGo;
                                break;
                            }
                        }
                    }
                }

                if (srcGo == null)
                {
                    AssetImporter imp = AssetImporter.GetAtPath(assetPath);
                    string msg = "[ModelBaker] FAILED to load GameObject from " + assetPath + " (importer=" + (imp != null ? imp.GetType().FullName : "null") + ")";
                    Debug.LogError(msg);
                    WriteDiagnosticLine(msg);
                    failedCount++;
                    continue;
                }

                GameObject instance = UnityEngine.Object.Instantiate(srcGo);
                instance.name = Path.GetFileNameWithoutExtension(assetPath);
                ClearHideFlagsRecursive(instance);

                Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
                totalRenderers += renderers.Length;
                string safeModelPrefix = relKey.Replace('/', '_').Replace(' ', '_');

                for (int r = 0; r < renderers.Length; r++)
                {
                    Renderer rend = renderers[r];
                    Material[] srcMats = rend.sharedMaterials;
                    if (srcMats == null || srcMats.Length == 0) continue;

                    Material[] nativeMats = new Material[srcMats.Length];
                    for (int m = 0; m < srcMats.Length; m++)
                    {
                        Material sm = srcMats[m];
                        nativeMats[m] = ConvertToNativeStandardMaterial(sm, safeModelPrefix, m, stdShader, convertedMatCache);
                    }
                    rend.sharedMaterials = nativeMats;
                }

                AssetDatabase.SaveAssets();

                string prefabPath = GeneratedPrefabsRoot + "/" + relKey + ".prefab";
                string prefabDir = Path.GetDirectoryName(prefabPath);
                if (!string.IsNullOrEmpty(prefabDir))
                {
                    EnsureAssetFolder(prefabDir.Replace('\\', '/'));
                }

                GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath, out bool prefabOk);
                UnityEngine.Object.DestroyImmediate(instance);

                if (savedPrefab == null && prefabOk)
                {
                    AssetDatabase.ImportAsset(prefabPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                    savedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                }

                if (savedPrefab == null)
                {
                    string msg = "[ModelBaker] Failed to save prefab: " + prefabPath + " (prefabOk=" + prefabOk + ")";
                    Debug.LogError(msg);
                    WriteDiagnosticLine(msg);
                    failedCount++;
                    continue;
                }

                registry.entries.Add(new ModelRegistryEntry
                {
                    key = relKey,
                    prefab = savedPrefab
                });
                bakedCount++;
            }

            EditorUtility.SetDirty(registry);
            AssetDatabase.SaveAssets();

            string summary = "[Life as Mahasiswa] ModelBaker DONE: baked=" + bakedCount + "/" + glbFiles.Length +
                             ", failed=" + failedCount + ", nativeMats=" + convertedMatCache.Count + ", totalRenderers=" + totalRenderers;
            Debug.Log(summary);
            WriteDiagnosticLine(summary);

            if (bakedCount < 55 || failedCount > 0 || totalRenderers == 0)
            {
                throw new Exception("[Life as Mahasiswa] FATAL: Model baking verification failed (baked=" + bakedCount +
                                    ", failed=" + failedCount + ", renderers=" + totalRenderers + "). Aborting to prevent cube fallback APK!");
            }
        }

        private static Material ConvertToNativeStandardMaterial(
            Material srcMat,
            string modelPrefix,
            int slotIndex,
            Shader stdShader,
            Dictionary<string, Material> cache)
        {
            Color col = Color.white;
            Texture baseTex = null;
            Vector2 texScale = Vector2.one;
            Vector2 texOffset = Vector2.zero;
            Texture normalTex = null;
            float metallic = 0.04f;
            float smoothness = 0.22f;
            bool isTransparent = false;
            string matRawName = srcMat != null && !string.IsNullOrEmpty(srcMat.name) ? srcMat.name : ("mat_" + slotIndex);

            if (srcMat != null)
            {
                if (srcMat.HasProperty("baseColorFactor")) col = srcMat.GetColor("baseColorFactor");
                else if (srcMat.HasProperty("_BaseColorFactor")) col = srcMat.GetColor("_BaseColorFactor");
                else if (srcMat.HasProperty("_BaseColor")) col = srcMat.GetColor("_BaseColor");
                else if (srcMat.HasProperty("_Color")) col = srcMat.GetColor("_Color");

                if (srcMat.HasProperty("baseColorTexture"))
                {
                    baseTex = srcMat.GetTexture("baseColorTexture");
                    texScale = srcMat.GetTextureScale("baseColorTexture");
                    texOffset = srcMat.GetTextureOffset("baseColorTexture");
                }
                else if (srcMat.HasProperty("_BaseColorTexture"))
                {
                    baseTex = srcMat.GetTexture("_BaseColorTexture");
                    texScale = srcMat.GetTextureScale("_BaseColorTexture");
                    texOffset = srcMat.GetTextureOffset("_BaseColorTexture");
                }
                else if (srcMat.HasProperty("_BaseMap"))
                {
                    baseTex = srcMat.GetTexture("_BaseMap");
                    texScale = srcMat.GetTextureScale("_BaseMap");
                    texOffset = srcMat.GetTextureOffset("_BaseMap");
                }
                else if (srcMat.HasProperty("_MainTex"))
                {
                    baseTex = srcMat.GetTexture("_MainTex");
                    texScale = srcMat.GetTextureScale("_MainTex");
                    texOffset = srcMat.GetTextureOffset("_MainTex");
                }

                if (srcMat.HasProperty("normalTexture")) normalTex = srcMat.GetTexture("normalTexture");
                else if (srcMat.HasProperty("_BumpMap")) normalTex = srcMat.GetTexture("_BumpMap");

                if (srcMat.HasProperty("metallicFactor")) metallic = Mathf.Clamp01(srcMat.GetFloat("metallicFactor"));
                else if (srcMat.HasProperty("_Metallic")) metallic = Mathf.Clamp01(srcMat.GetFloat("_Metallic"));

                if (srcMat.HasProperty("roughnessFactor"))
                {
                    float rough = Mathf.Clamp01(srcMat.GetFloat("roughnessFactor"));
                    smoothness = Mathf.Clamp(1f - rough, 0.08f, 0.55f);
                }
                else if (srcMat.HasProperty("_Glossiness"))
                {
                    smoothness = Mathf.Clamp(srcMat.GetFloat("_Glossiness"), 0.08f, 0.55f);
                }

                isTransparent = col.a < 0.96f || srcMat.renderQueue >= 2900;
            }

            if (texScale == Vector2.zero) texScale = Vector2.one;

            string safeMatName = SanitizeFileName(modelPrefix + "_" + matRawName + "_" + slotIndex);
            string cacheKey = safeMatName;
            if (cache.TryGetValue(cacheKey, out Material existing) && existing != null)
            {
                return existing;
            }

            string matPath = GeneratedMatsRoot + "/" + safeMatName + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(stdShader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = stdShader;
            }

            mat.color = col;
            if (baseTex != null && AssetDatabase.Contains(baseTex))
            {
                mat.mainTexture = baseTex;
                mat.mainTextureScale = texScale;
                mat.mainTextureOffset = texOffset;
            }
            else
            {
                mat.mainTexture = null;
            }

            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smoothness);

            if (normalTex != null && AssetDatabase.Contains(normalTex))
            {
                mat.SetTexture("_BumpMap", normalTex);
                mat.EnableKeyword("_NORMALMAP");
            }
            else
            {
                mat.SetTexture("_BumpMap", null);
                mat.DisableKeyword("_NORMALMAP");
            }

            if (isTransparent)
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
            else
            {
                mat.SetFloat("_Mode", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = -1;
            }

            EditorUtility.SetDirty(mat);
            cache[cacheKey] = mat;
            return mat;
        }

        private static void ClearHideFlagsRecursive(GameObject go)
        {
            if (go == null) return;
            go.hideFlags = HideFlags.None;
            Component[] comps = go.GetComponents<Component>();
            for (int i = 0; i < comps.Length; i++)
            {
                if (comps[i] != null) comps[i].hideFlags = HideFlags.None;
            }
            Transform t = go.transform;
            for (int c = 0; c < t.childCount; c++)
            {
                ClearHideFlagsRecursive(t.GetChild(c).gameObject);
            }
        }

        private static string SanitizeFileName(string raw)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            string s = raw;
            for (int i = 0; i < invalid.Length; i++) s = s.Replace(invalid[i], '_');
            s = s.Replace(' ', '_').Replace('.', '_').Replace(':', '_');
            if (s.Length > 72) s = s.Substring(0, 72);
            return s;
        }

        private static void ConfigureSpritesInFolder(string folder)
        {
            if (!Directory.Exists(folder)) return;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new string[] { folder });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;

                bool changed = false;
                if (imp.textureType != TextureImporterType.Sprite)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    changed = true;
                }
                if (imp.spriteImportMode != SpriteImportMode.Single)
                {
                    imp.spriteImportMode = SpriteImportMode.Single;
                    changed = true;
                }

                Vector4 targetBorder = path.Contains("ui_circle")
                    ? Vector4.zero
                    : (path.Contains("ui_pill") ? new Vector4(24f, 0f, 24f, 0f) : new Vector4(28f, 28f, 28f, 28f));

                if (imp.spriteBorder != targetBorder)
                {
                    imp.spriteBorder = targetBorder;
                    changed = true;
                }

                if (changed) imp.SaveAndReimport();
            }
        }

        private static void ConfigureTexturesInFolder(string folder, TextureWrapMode wrap)
        {
            if (!Directory.Exists(folder)) return;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new string[] { folder });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;

                bool changed = false;
                bool isNormal = path.EndsWith("_normal.png", StringComparison.OrdinalIgnoreCase);

                if (isNormal && imp.textureType != TextureImporterType.NormalMap)
                {
                    imp.textureType = TextureImporterType.NormalMap;
                    changed = true;
                }
                if (imp.wrapMode != wrap)
                {
                    imp.wrapMode = wrap;
                    changed = true;
                }
                if (imp.anisoLevel < 4)
                {
                    imp.anisoLevel = 4;
                    changed = true;
                }
                if (changed) imp.SaveAndReimport();
            }
        }

        private static void IncludeRuntimeShaders()
        {
            UnityEngine.Object[] gfxAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (gfxAssets == null || gfxAssets.Length == 0) return;

            SerializedObject so = new SerializedObject(gfxAssets[0]);
            SerializedProperty prop = so.FindProperty("m_AlwaysIncludedShaders");
            if (prop == null || !prop.isArray) return;

            HashSet<Shader> existing = new HashSet<Shader>();
            for (int i = 0; i < prop.arraySize; i++)
            {
                Shader s = prop.GetArrayElementAtIndex(i).objectReferenceValue as Shader;
                if (s != null) existing.Add(s);
            }

            string[] wantedShaders =
            {
                "Unlit/Texture",
                "Unlit/Color",
                "Skybox/Procedural",
                "Sprites/Default"
            };

            for (int i = 0; i < wantedShaders.Length; i++)
            {
                Shader s = Shader.Find(wantedShaders[i]);
                if (s != null && !existing.Contains(s))
                {
                    int idx = prop.arraySize;
                    prop.InsertArrayElementAtIndex(idx);
                    prop.GetArrayElementAtIndex(idx).objectReferenceValue = s;
                    existing.Add(s);
                }
            }

            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        private static void EnsureReferenceMaterials()
        {
            string matDir = "Assets/Resources/Materials";
            EnsureAssetFolder("Assets/Resources");
            EnsureAssetFolder(matDir);

            Shader std = Shader.Find("Standard");
            if (std == null) return;

            string opaquePath = matDir + "/StandardOpaqueRef.mat";
            if (!File.Exists(opaquePath))
            {
                Material op = new Material(std);
                op.color = Color.white;
                AssetDatabase.CreateAsset(op, opaquePath);
            }

            string bumpPath = matDir + "/StandardBumpRef.mat";
            if (!File.Exists(bumpPath))
            {
                Material bp = new Material(std);
                bp.color = Color.white;
                Texture2D normalRef = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Textures/tex_sidewalk_normal.png");
                if (normalRef != null) bp.SetTexture("_BumpMap", normalRef);
                bp.EnableKeyword("_NORMALMAP");
                AssetDatabase.CreateAsset(bp, bumpPath);
            }

            string transPath = matDir + "/StandardTransRef.mat";
            if (!File.Exists(transPath))
            {
                Material tr = new Material(std);
                tr.SetFloat("_Mode", 3f);
                tr.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                tr.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                tr.SetInt("_ZWrite", 0);
                tr.DisableKeyword("_ALPHATEST_ON");
                tr.EnableKeyword("_ALPHABLEND_ON");
                tr.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                tr.renderQueue = 3000;
                AssetDatabase.CreateAsset(tr, transPath);
            }
            AssetDatabase.SaveAssets();
        }

        private static void LogReportErrors(BuildReport report)
        {
            if (report == null || report.steps == null) return;
            for (int s = 0; s < report.steps.Length; s++)
            {
                BuildStep step = report.steps[s];
                if (step.messages == null) continue;
                for (int m = 0; m < step.messages.Length; m++)
                {
                    if (step.messages[m].type == LogType.Error || step.messages[m].type == LogType.Exception)
                    {
                        string msg = "[BuildStep " + step.name + "] " + step.messages[m].content;
                        Debug.LogError(msg);
                        WriteDiagnosticLine(msg);
                    }
                }
            }
        }

        private static void EnsureSceneAndSettings(bool buildAppBundle)
        {
            string sceneDir = Path.GetDirectoryName(ScenePath);
            if (!string.IsNullOrEmpty(sceneDir))
            {
                EnsureAssetFolder(sceneDir.Replace('\\', '/'));
            }

            if (!File.Exists(ScenePath))
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GameObject root = new GameObject("LifeAsMahasiswaGame");
                root.AddComponent<LifeAsMahasiswaGame>();
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            ConfigureAndroidPlayerSettings(buildAppBundle);
        }

        private static void ConfigureAndroidPlayerSettings(bool buildAppBundle)
        {
            PlayerSettings.companyName = "JogjaIndieStudio";
            PlayerSettings.productName = "Life as Mahasiswa";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.jogjaindie.lifeasmahasiswa");
            PlayerSettings.bundleVersion = "1.2.0";
            PlayerSettings.Android.bundleVersionCode = 3;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            EditorUserBuildSettings.buildAppBundle = buildAppBundle;
        }

        private static void ConfigureKeystoreFromEnv()
        {
            string keystorePath = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_NAME");
            string keystorePass = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_PASS");
            string keyAlias = Environment.GetEnvironmentVariable("ANDROID_KEYALIAS_NAME");
            string keyAliasPass = Environment.GetEnvironmentVariable("ANDROID_KEYALIAS_PASS");

            if (!string.IsNullOrEmpty(keystorePath) && File.Exists(keystorePath) &&
                !string.IsNullOrEmpty(keystorePass) && !string.IsNullOrEmpty(keyAlias) && !string.IsNullOrEmpty(keyAliasPass))
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = keystorePath;
                PlayerSettings.Android.keystorePass = keystorePass;
                PlayerSettings.Android.keyaliasName = keyAlias;
                PlayerSettings.Android.keyaliasPass = keyAliasPass;
                Debug.Log("[Life as Mahasiswa] Custom Android keystore configured from environment.");
            }
            else
            {
                PlayerSettings.Android.useCustomKeystore = false;
            }
        }

        private static string GetArg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }
            return null;
        }

        private static bool HasArg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static void RunAndroidBuild(string outputPath)
        {
            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new string[] { ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("[Life as Mahasiswa] Build SUKSES: " + Path.GetFullPath(outputPath) + " (" + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB)");
            }
            else
            {
                LogReportErrors(report);
                Debug.LogError("[Life as Mahasiswa] Build GAGAL: " + report.summary.result);
            }
        }
    }
}
#endif
