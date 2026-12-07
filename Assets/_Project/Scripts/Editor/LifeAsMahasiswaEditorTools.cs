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

namespace LifeAsMahasiswa.Editor
{
    public static class LifeAsMahasiswaEditorTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/MainGame.unity";

        [MenuItem("Life as Mahasiswa/1. Setup Main Scene & Android Settings")]
        public static void SetupMainSceneAndAndroid()
        {
            ConfigureVisualAssetsForBuild();
            EnsureSceneAndSettings(true);
            AssetDatabase.Refresh();
            Debug.Log("[Life as Mahasiswa] Scene MainGame.unity & pengaturan Android (IL2CPP + ARM64 + AAB) siap! Tekan Play untuk mencoba.");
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
                    Debug.LogError("[Life as Mahasiswa] Cloud CI build failed: " + report.summary.result);
                    EditorApplication.Exit(1);
                    return;
                }

                Debug.Log("[Life as Mahasiswa] Cloud CI build SUCCEEDED: " + buildPath + " (" + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB)");
                EditorApplication.Exit(0);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                EditorApplication.Exit(1);
            }
        }

        private static void ConfigureVisualAssetsForBuild()
        {
            ConfigureSpritesInFolder("Assets/Resources/UI");
            ConfigureTexturesInFolder("Assets/Resources/Textures", TextureWrapMode.Repeat);
            ConfigureTexturesInFolder("Assets/Resources/Signs", TextureWrapMode.Clamp);
            IncludeRuntimeShaders();
            EnsureReferenceMaterials();
            AssetDatabase.Refresh();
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

                if (imp.wrapMode != wrap)
                {
                    imp.wrapMode = wrap;
                    imp.SaveAndReimport();
                }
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
            if (!Directory.Exists(matDir)) Directory.CreateDirectory(matDir);

            Shader std = Shader.Find("Standard");
            if (std == null) return;

            string opaquePath = matDir + "/StandardOpaqueRef.mat";
            if (!File.Exists(opaquePath))
            {
                Material op = new Material(std);
                op.color = Color.white;
                AssetDatabase.CreateAsset(op, opaquePath);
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
                        Debug.LogError("[BuildStep " + step.name + "] " + step.messages[m].content);
                    }
                }
            }
        }

        private static void EnsureSceneAndSettings(bool buildAppBundle)
        {
            string sceneDir = Path.GetDirectoryName(ScenePath);
            if (!string.IsNullOrEmpty(sceneDir) && !Directory.Exists(sceneDir))
            {
                Directory.CreateDirectory(sceneDir);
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
            PlayerSettings.bundleVersion = "1.1.0";
            PlayerSettings.Android.bundleVersionCode = 2;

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
