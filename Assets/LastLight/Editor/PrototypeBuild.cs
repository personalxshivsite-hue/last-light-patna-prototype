using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastLight.Editor
{
    public static class PrototypeBuild
    {
        public const string ScenePath = "Assets/LastLight/Scenes/LastLightPatnaPrototype.unity";
        private const string Package = "in.lastlight.prototypes.patnacurb";

        [MenuItem("Last Light/Open comparison scene", false, 1)]
        public static void Open()
        {
            RequireScene();
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Last Light/Set scene and play", false, 2)]
        public static void OpenAndPlay()
        {
            RequireScene();
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Last Light/Build Android DEVELOPMENT APK", false, 20)]
        public static void AndroidMenu()
        {
            string output = EditorUtility.SaveFilePanel("Debug-signed Android comparison build",
                Path.Combine(Directory.GetCurrentDirectory(), "Builds"), "Last-Light-Patna-Unity-Dev", "apk");
            if (string.IsNullOrWhiteSpace(output)) return;
            Build(output);
        }

        // Windows/macOS/Linux: -projectPath <dir> -buildTarget Android -batchmode -quit
        // -executeMethod LastLight.Editor.PrototypeBuild.AndroidFromCommandLine
        public static void AndroidFromCommandLine()
        {
            Build(Path.Combine(Directory.GetCurrentDirectory(), "Builds", "Last-Light-Patna-Unity-Dev.apk"));
        }

        [MenuItem("Last Light/Verify journey rules", false, 10)]
        public static void VerifyRules()
        {
            Check(RideSchedule.At(18f) == RideSchedule.Phase.Waiting, "Arrival phase");
            Check(RideSchedule.At(19f) == RideSchedule.Phase.Boarding, "Opening phase");
            Check(!RideSchedule.CanBoard(19.1f, 0f), "Doors not open far enough");
            Check(RideSchedule.CanBoard(21f, 1.99f), "Reachable stationary boarding");
            Check(!RideSchedule.CanBoard(21f, 2.01f), "Too far");
            Check(!RideSchedule.CanBoard(41.95f, 0f), "Closing doors reject boarding");
            Check(!RideSchedule.CanBoard(45f, 0f), "Moving train rejects boarding");
            Check(RideSchedule.CarX(0f) == -32f && RideSchedule.CarX(18f) == 0f && RideSchedule.CarX(60f) == 33f, "Travel span");
            Check(!RideSchedule.CanBoardAuto(14.99f, 0f), "Moving auto rejects boarding");
            Check(RideSchedule.CanBoardAuto(15f, 1.6f), "Stopped auto accepts nearby boarding");
            Check(!RideSchedule.CanBoardAuto(31f, 0f), "Departing auto rejects boarding");
            Check(RideSchedule.AutoX(0f) == -12f && RideSchedule.AutoX(15f) == 0f && RideSchedule.AutoX(50f) == 16f, "Auto travel span");
            int passengerChecks=PassengerRuleChecks.Run();
            Debug.Log("Last Light: 12 original journey checks and "+passengerChecks+" new passenger checks passed.");
        }

        private static void Check(bool ok, string description)
        {
            if (!ok) throw new InvalidOperationException("Journey rule failed: " + description);
        }

        private static void RequireScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
                throw new InvalidOperationException("Missing prototype scene. Open the extracted project root, not its Assets folder.");
        }

        internal static void ConfigureAndroidPlayer()
        {
            PlayerSettings.companyName = "Last Light";
            PlayerSettings.productName = "Last Light - Patna Prototype";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, Package);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        }

        private static void Build(string output)
        {
            RequireScene();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Android Build Support is not installed in this Unity Editor. Add Android SDK & NDK Tools and OpenJDK in Unity Hub.");
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Select Android in File > Build Profiles, then retry. For batch mode use -buildTarget Android.");
            VerifyRules();
            // Offline test build. Never upload or write a store signing keystore.
            EditorUserBuildSettings.buildAppBundle = false;
            ConfigureAndroidPlayer();
            PlayerSettings.Android.useCustomKeystore = false;
            string full = Path.GetFullPath(output);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { ScenePath }, locationPathName = full, target = BuildTarget.Android,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Android development build failed: " + report.summary.result + " (" + report.summary.totalErrors + " errors). See Editor.log.");
            Debug.Log("Development APK created: " + full + " (" + report.summary.totalSize + " bytes)");
        }
    }
}
