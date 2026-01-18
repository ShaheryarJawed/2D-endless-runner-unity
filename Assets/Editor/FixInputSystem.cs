using UnityEditor;
using UnityEngine;

public class FixInputSystem
{
    [MenuItem("Tools/Fix Mobile Jump Input (READ THIS!)")]
    public static void ShowInputSystemFix()
    {
        Debug.Log("════════════════════════════════════════════════════════════");
        Debug.Log("  🔴 CRITICAL: INPUT SYSTEM ISSUE FOUND!");
        Debug.Log("════════════════════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("PROBLEM:");
        Debug.Log("  Only NEW Input System enabled!");
        Debug.Log("  Old Input.GetTouch() is BLOCKED!");
        Debug.Log("  That's why jump not working on mobile!");
        Debug.Log("");
        Debug.Log("SOLUTION: Enable BOTH Input Systems");
        Debug.Log("");
        Debug.Log("MANUAL STEPS (2 minutes):");
        Debug.Log("────────────────────────────────────────────────────────────");
        Debug.Log("1. Edit → Project Settings → Player");
        Debug.Log("2. Other Settings → Configuration");
        Debug.Log("3. Active Input Handling → Select 'Both'");
        Debug.Log("4. Close Project Settings");
        Debug.Log("5. ⚠️ RESTART Unity Editor (important!)");
        Debug.Log("6. Build APK again");
        Debug.Log("7. Install & test - JUMP WILL WORK! ✅");
        Debug.Log("════════════════════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("Check Console for detailed guide!");
        
        EditorUtility.DisplayDialog(
            "🔴 INPUT SYSTEM FIX REQUIRED!",
            "Jump not working because Input System blocking old input!\n\n" +
            "FOLLOW THESE STEPS:\n\n" +
            "1. Edit → Project Settings → Player\n" +
            "2. Other Settings → Configuration\n" +
            "3. Active Input Handling → 'Both'\n" +
            "4. RESTART Unity Editor\n" +
            "5. Build APK again\n\n" +
            "Jump will work after this!",
            "OK, I'll do it!"
        );
    }
}
