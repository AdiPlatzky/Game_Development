using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Editor tool: builds the game for the web (itch.io). Menu: OralQuest / Build WebGL.
/// The output folder can be set with the environment variable ORALQUEST_BUILD_DIR.
/// </summary>
public static class WebGLBuilder
{
    private const string BuildDirVariable = "ORALQUEST_BUILD_DIR";
    private const string DefaultFolderName = "OralQuest_WebGL_Build";
    private const ulong BytesPerMegabyte = 1024 * 1024;

    [MenuItem("OralQuest/Build WebGL")]
    public static void Build()
    {
        WebGLBuildFix.ApplyFix();

        // Plain files, no compression: works on itch.io and on a simple local web server.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;

        string folder = Environment.GetEnvironmentVariable(BuildDirVariable);
        if (string.IsNullOrEmpty(folder))
            folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), DefaultFolderName);

        var options = new BuildPlayerOptions
        {
            scenes = Array.ConvertAll(Array.FindAll(EditorBuildSettings.scenes, s => s.enabled), s => s.path),
            locationPathName = folder,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"WebGL build {report.summary.result}: {folder} ({report.summary.totalSize / BytesPerMegabyte} MB)");
        if (report.summary.result != BuildResult.Succeeded && Application.isBatchMode)
            EditorApplication.Exit(1);
    }
}
