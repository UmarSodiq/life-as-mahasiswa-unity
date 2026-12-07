#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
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
            EnsureSceneAndSettings(true);
            AssetDatabase.Refresh();
            Debug.Log("[Life as Mahasiswa] Scene MainGame.unity & pengaturan Android (IL2CPP + ARM64 + AAB) siap! Tekan Play untuk mencoba.");
        }

        [MenuItem("Life as Mahasiswa/2. Build Android AAB (Play Store)")]
        public static void BuildAndroidAAB()
        {
            EnsureSceneAndSettings(true);
            RunAndroidBuild("Builds/Android/LifeAsMahasiswa.aab");
        }

        [MenuItem("Life as Mahasiswa/3. Build Android APK (Test HP)")]
        public static void BuildAndroidAPK()
        {
            EnsureSceneAndSettings(false);
            RunAndroidBuild("Builds/Android/LifeAsMahasiswa.apk");
        }

        /// <summary>
        /// Pre-export hook for Unity Build Automation (cloud.unity.com).
        /// </summary>
        public static void PreExportSetup()
        {
            EnsureSceneAndSettings(EditorUserBuildSettings.buildAppBundle);
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// Headless entry point for GitHub Actions (game-ci/unity-builder).
        /// </summary>
        public static void BuildFromCloudCI()
        {
            string buildPath = GetArg("-customBuildPath");
            if (string.IsNullOrEmpty(buildPath))
            {
                buildPath = "build/Android/LifeAsMahasiswa.apk";
            }

            bool hasAabFlag = HasArg("-androidAppBundle");
            bool isAab = hasAabFlag || buildPath.EndsWith(".aab", StringComparison.OrdinalIgnoreCase);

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
                throw new Exception("[Life as Mahasiswa] Cloud CI build failed: " + report.summary.result);
            }

            Debug.Log("[Life as Mahasiswa] Cloud CI build SUCCEEDED: " + buildPath + " (" + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB)");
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
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.jogjaindie.lifeasmahasiswa");
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 1;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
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
                Debug.LogError("[Life as Mahasiswa] Build GAGAL: " + report.summary.result);
            }
        }
    }
}
#endif
