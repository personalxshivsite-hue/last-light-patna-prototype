using System;
using UnityEditor;
using UnityEngine;

namespace LastLight.Editor
{
    public static class CloudAndroidBuild
    {
        // Unity Build Automation Pre-Export: settings and rule checks only.
        public static void PreExport()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("The Last Light prototype target must be Android.");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(PrototypeBuild.ScenePath) == null)
                throw new InvalidOperationException("The Last Light prototype scene is missing.");
            PrototypeBuild.ConfigureAndroidPlayer();
            PrototypeBuild.VerifyRules();
            Debug.Log("Last Light cloud pre-export: IL2CPP, ARM64, GLES3, minimum API 26.");
        }
    }
}
