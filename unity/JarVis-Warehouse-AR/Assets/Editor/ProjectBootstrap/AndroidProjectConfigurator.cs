using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProjectBootstrap
{
    public static class AndroidProjectConfigurator
    {
        public static void Configure()
        {
            ApplySettings();
            EditorApplication.Exit(0);
        }

        public static void ApplySettings()
        {
            PlayerSettings.companyName = "TEEP";
            PlayerSettings.productName = "Jarvis";
            PlayerSettings.SetApplicationIdentifier(
                NamedBuildTarget.Android,
                "com.teep.jarviswarehousear"
            );
            PlayerSettings.bundleVersion = "0.4.14";
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.Android.bundleVersionCode = 38;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(
                NamedBuildTarget.Android,
                ScriptingImplementation.IL2CPP
            );
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gcIncremental = true;
            PlayerSettings.SetManagedStrippingLevel(
                NamedBuildTarget.Android,
                ManagedStrippingLevel.Medium
            );
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.OpenGLES3 }
            );

            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            QualitySettings.shadowDistance = 35f;

            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android,
                BuildTarget.Android
            );
            JarvisLauncherIcon.Apply();
            AssetDatabase.SaveAssets();
            Debug.Log("[AndroidProjectConfigurator] Samsung S20 Ultra baseline applied.");
        }
    }
}
