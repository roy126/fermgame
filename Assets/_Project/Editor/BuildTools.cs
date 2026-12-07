using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FermGame.Editor
{
    public static class BuildTools
    {
        [MenuItem("FermGame/Build/Android APK")]
        public static void BuildAndroid()
        {
            Directory.CreateDirectory("Builds");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;
            Build("Builds/FermGame.apk");
        }

        [MenuItem("FermGame/Build/Android Emulator APK")]
        public static void BuildAndroidEmulator()
        {
            Directory.CreateDirectory("Builds");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
            EditorUserBuildSettings.buildAppBundle = false;
            Build("Builds/FermGame-emulator.apk");
        }

        [MenuItem("FermGame/Build/Android AAB")]
        public static void BuildAndroidBundle()
        {
            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = true;
            Build("Builds/FermGame.aab");
        }

        private static void Build(string path)
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Build succeeded: {path} ({report.summary.totalSize} bytes)");
            }
            else
            {
                Debug.LogError("Build failed: " + report.summary.result);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }
    }
}
