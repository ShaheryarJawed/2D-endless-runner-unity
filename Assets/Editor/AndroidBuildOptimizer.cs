using UnityEngine;
using UnityEditor;
using UnityEditor.Build;

public class AndroidBuildOptimizer
{
    [MenuItem("Build/Optimize Android Settings")]
    public static void OptimizeForAndroid()
    {
        PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
        PlayerSettings.Android.forceInternetPermission = false;
        PlayerSettings.Android.forceSDCardPermission = false;
        PlayerSettings.statusBarHidden = true;
        PlayerSettings.Android.startInFullscreen = true;
        PlayerSettings.Android.splashScreenScale = AndroidSplashScreenScale.ScaleToFit;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.MTRendering = true;
        PlayerSettings.graphicsJobs = true;
        
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        QualitySettings.antiAliasing = 0;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
        QualitySettings.shadows = ShadowQuality.Disable;
        
        Debug.Log("✅ Android Build Settings Optimized!");
        Debug.Log("• Screen Orientation: Landscape");
        Debug.Log("• Fullscreen: Enabled");
        Debug.Log("• Target FPS: 60");
        Debug.Log("• Architecture: ARM64");
        Debug.Log("• Scripting Backend: IL2CPP");
    }
}
