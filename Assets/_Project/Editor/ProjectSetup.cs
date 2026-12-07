using System.IO;
using FermGame.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FermGame.Editor
{
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/_Project/Scenes/Prototype.unity";

        [MenuItem("FermGame/Setup/Create Prototype Scene")]
        public static void CreatePrototypeScene()
        {
            Directory.CreateDirectory("Assets/_Project/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraGo.tag = "MainCamera";
            var camera = cameraGo.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.56f, 0.78f, 0.92f);
            camera.fieldOfView = 40f;
            cameraGo.AddComponent<FarmCamera>();

            var lightGo = new GameObject("Sun", typeof(Light));
            var light = lightGo.GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.84f);
            light.intensity = 1.05f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            var bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<GameBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Prototype scene created at " + ScenePath);
        }

        [MenuItem("FermGame/Setup/Configure Player Settings")]
        public static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "roy126";
            PlayerSettings.productName = "FermGame";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.roy126.fermgame");

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.stripEngineCode = false;

            AssetDatabase.SaveAssets();
            Debug.Log("Android player settings configured.");
        }

        [MenuItem("FermGame/Setup/Create Prototype Material")]
        public static void CreatePrototypeMaterial()
        {
            Directory.CreateDirectory("Assets/_Project/Resources");
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("No usable shader found.");
                return;
            }

            string path = "Assets/_Project/Resources/Prototype.mat";
            var material = new Material(shader) { color = Color.white };
            AssetDatabase.CreateAsset(material, path);
            AssetDatabase.SaveAssets();
            Debug.Log("Prototype material created: " + path + " shader=" + shader.name);
        }

        [MenuItem("FermGame/Setup/Configure Graphics")]
        public static void ConfigureGraphics()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("No usable shader found for always-included list.");
                return;
            }

            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0)
            {
                Debug.LogWarning("GraphicsSettings.asset not found.");
                return;
            }

            var serialized = new SerializedObject(assets[0]);
            var list = serialized.FindProperty("m_AlwaysIncludedShaders");
            if (list == null)
            {
                Debug.LogWarning("m_AlwaysIncludedShaders not found.");
                return;
            }

            for (int i = 0; i < list.arraySize; i++)
            {
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == shader) return;
            }

            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            Debug.Log("Added shader to always-included list: " + shader.name);
        }

        [MenuItem("FermGame/Setup/Configure Android Tools")]
        public static void ConfigureAndroidTools()
        {
            string sdk = "D:/tools/SDK";
            string ndk27 = "D:/tools/SDK/ndk/27.2.12479018";
            string ndk28 = "D:/tools/SDK/ndk/28.2.13676358";
            string jdk = "D:/tools/jdk17/jdk-17.0.21.1+2";

            if (Directory.Exists(sdk))
            {
                EditorPrefs.SetString("AndroidSdkRoot", sdk);
                EditorPrefs.SetString("AndroidSdkRootR23", sdk);
            }

            if (Directory.Exists(ndk27))
            {
                EditorPrefs.SetString("AndroidNdkRoot", ndk27);
                EditorPrefs.SetString("AndroidNdkRootR23", ndk27);
                EditorPrefs.SetString("AndroidNdkRootR27", ndk27);
            }

            if (Directory.Exists(ndk28)) EditorPrefs.SetString("AndroidNdkRootR28", ndk28);
            if (Directory.Exists(jdk))
            {
                EditorPrefs.SetString("JdkPath", jdk);
                EditorPrefs.SetString("JavaHome", jdk);
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            Debug.Log("Android tools configured. SDK=" + sdk + " NDK=" + ndk27 + " JDK=" + jdk);
        }

        [MenuItem("FermGame/Setup/Configure All")]
        public static void ConfigureAll()
        {
            ConfigurePlayerSettings();
            ConfigureAndroidTools();
            ConfigureGraphics();
            CreatePrototypeMaterial();
            CreatePrototypeScene();
        }
    }
}
