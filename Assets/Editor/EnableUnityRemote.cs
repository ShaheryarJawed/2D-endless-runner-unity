using UnityEditor;
using UnityEngine;

public class EnableUnityRemote
{
    [MenuItem("Tools/Enable Unity Remote for Android")]
    public static void SetupUnityRemote()
    {
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("   UNITY REMOTE SETUP FOR ANDROID");
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("MANUAL STEPS (One-time setup):");
        Debug.Log("");
        Debug.Log("1. PHONE SETUP:");
        Debug.Log("   • Play Store → Install 'Unity Remote 6'");
        Debug.Log("   • Settings → About Phone → Tap 'Build Number' 7 times");
        Debug.Log("   • Settings → Developer Options → Enable 'USB Debugging'");
        Debug.Log("");
        Debug.Log("2. UNITY EDITOR:");
        Debug.Log("   • Edit → Project Settings → Editor");
        Debug.Log("   • Unity Remote → Device: 'Any Android Device'");
        Debug.Log("");
        Debug.Log("3. CONNECT & TEST:");
        Debug.Log("   • Connect phone via USB cable");
        Debug.Log("   • Open Unity Remote app on phone");
        Debug.Log("   • Press PLAY button in Unity Editor");
        Debug.Log("   • Game will display on phone!");
        Debug.Log("   • Touch phone screen to test jump!");
        Debug.Log("");
        Debug.Log("✅ NO APK BUILD NEEDED - INSTANT TESTING!");
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("For detailed guide, check: /Assets/UNITY_REMOTE_SETUP.txt");
    }
}
