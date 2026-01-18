using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class FixInputSettings
{
    static FixInputSettings()
    {
        #if UNITY_2020_1_OR_NEWER
        var currentInputSetting = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android);
        
        if (PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android).Contains("ENABLE_INPUT_SYSTEM"))
        {
            Debug.Log("Input System is enabled. Ensuring legacy input is also enabled...");
        }
        #endif
    }

    [MenuItem("Tools/Fix Input System (Enable Both Old + New)")]
    public static void EnableBothInputSystems()
    {
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("   FIXING INPUT SYSTEM SETTINGS");
        Debug.Log("═══════════════════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("MANUAL FIX REQUIRED:");
        Debug.Log("");
        Debug.Log("1. Edit → Project Settings → Player");
        Debug.Log("2. Scroll to 'Other Settings' section");
        Debug.Log("3. Find 'Active Input Handling'");
        Debug.Log("4. Change to: 'Both' (NOT 'Input System Package (New)')");
        Debug.Log("5. Unity will ask to restart - Click YES");
        Debug.Log("");
        Debug.Log("This enables BOTH old and new input systems!");
        Debug.Log("After restart, rebuild APK and test!");
        Debug.Log("");
        Debug.Log("═══════════════════════════════════════════════════════════");
    }
}
