using UnityEditor;
using UnityEngine;

public static class WebGLBuildFix
{
    [MenuItem("OralQuest/Fix WebGL Build")]
    public static void ApplyFix()
    {
        string path =
            "Packages/com.unity.dt.app-ui/" +
            "Runtime/Core/Platform/WebGL/Plugins/" +
            "libAppUITextMateLib.a";

        PluginImporter plugin =
            AssetImporter.GetAtPath(path) as PluginImporter;

        if (plugin == null)
        {
            Debug.LogError("TextMate plugin not found.");
            return;
        }

        if (plugin.GetCompatibleWithAnyPlatform())
        {
            plugin.SetExcludeFromAnyPlatform(
                BuildTarget.WebGL, true);
        }
        else
        {
            plugin.SetCompatibleWithPlatform(
                BuildTarget.WebGL, false);
        }

        plugin.SaveAndReimport();

        // Undo our previous linker workaround.
        string args =
            PlayerSettings.WebGL.emscriptenArgs ?? "";

        PlayerSettings.WebGL.emscriptenArgs =
            args.Replace("-lembind", "").Trim();

        AssetDatabase.SaveAssets();

        Debug.Log("TextMate excluded from WebGL successfully.");
    }
}
