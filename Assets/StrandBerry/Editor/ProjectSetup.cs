using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>
    /// Creates the scene and sets the player options for a portrait phone game when the project has no scene yet.
    /// After an update of the game it only sets the new version and the icon. Also adds the StrandBerry menu.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/StrandBerry/Scenes/Game.unity", Apk = "Builds/StrandBerry.apk", Id = "com.strandberry.game",
            Icons = "Assets/StrandBerry/Icons/", Version = "0.1.17";
        const string PanelPath = "Assets/StrandBerry/Resources/StrandBerry/Panel.asset", ThemePath = "Assets/StrandBerry/Resources/StrandBerry/Theme.tss";
        const int VersionCode = 18;

        static ProjectSetup()
        {
            EditorApplication.delayCall += Apply;
        }

        /// <summary>A higher version number set by hand in the Player settings stays as it is.</summary>
        static bool UpToDate
        {
            get { return File.Exists(ScenePath) && PlayerSettings.Android.bundleVersionCode >= VersionCode; }
        }

        static void Apply()
        {
            if (UpToDate || EditorApplication.isPlayingOrWillChangePlaymode) return;

            PlayerSettings.bundleVersion = Version;
            PlayerSettings.Android.bundleVersionCode = VersionCode;
            SetIcons();
            if (!File.Exists(PanelPath)) MakePanel();
            if (!File.Exists(ScenePath)) FirstSetup();
            AssetDatabase.SaveAssets();
        }

        /// <summary>The panel settings must be a file, so that the interface shaders go into the build.</summary>
        static void MakePanel()
        {
            File.WriteAllText(ThemePath, "@import url(\"unity-theme://default\");\n");
            AssetDatabase.ImportAsset(ThemePath);
            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            AssetDatabase.CreateAsset(panel, PanelPath);
        }

        static void FirstSetup()
        {
            PlayerSettings.companyName = "StrandBerry";
            PlayerSettings.productName = "StrandBerry";
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, Id);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, Id);
            // 64-bit needs IL2CPP, and current Android phones run only 64-bit apps.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // The game builds its whole interface in code, so the scene stays empty.
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        /// <summary>
        /// The plain icon for every platform, then the layered Android icon, which the phone cuts into its own shape:
        /// background, foreground and one colour for themed icons.
        /// </summary>
        static void SetIcons()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(Icons + "icon.png");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            var layers = new[] { "iconBack", "iconFront", "iconMono" };
            // Without Android Build Support this list is empty.
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
                foreach (var i in icons)
                {
                    if (i.maxLayerCount < 2) { i.SetTexture(icon); continue; }
                    for (int layer = 0; layer < Mathf.Min(i.maxLayerCount, layers.Length); layer++)
                        i.SetTexture(AssetDatabase.LoadAssetAtPath<Texture2D>(Icons + layers[layer] + ".png"), layer);
                }
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
            }
        }

        /// <summary>Leaves unused code out of the APK and prefers small native code.</summary>
        static void KeepSmall()
        {
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.High);
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSize);
            PlayerSettings.Android.minifyRelease = true;
        }

        [MenuItem("StrandBerry/Build and Run on Phone")]
        static void BuildAndRun() { Build(BuildOptions.AutoRunPlayer); }

        [MenuItem("StrandBerry/Build APK Only")]
        static void BuildOnly() { Build(BuildOptions.ShowBuiltPlayer); }

        /// <summary>Called by LaunchWick, which reads the exit code.</summary>
        public static void BuildFromControls() { EditorApplication.Exit(Build(BuildOptions.None) ? 0 : 1); }

        static bool Build(BuildOptions options)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                if (!Application.isBatchMode) EditorUtility.DisplayDialog("StrandBerry", "Android Build Support is not installed for this Unity version.\n\n" +
                    "Unity Hub > Installs > gear icon on this version > Add modules > tick Android Build Support with both items under it > Install.", "OK");
                return false;
            }
            Apply();
            KeepSmall();
            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = Apk,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = options
            });
            if (report.summary.result != BuildResult.Succeeded) return false;
            Debug.Log("StrandBerry: APK saved to " + Path.GetFullPath(Apk));
            return true;
        }
    }
}
