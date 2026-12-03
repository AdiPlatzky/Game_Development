using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Garden.Editor
{
    /// <summary>
    /// Editor-only. Menu "Garden/Build WebGL" (or -executeMethod Garden.Editor.GardenWebGLBuild.Build
    /// -buildOutput FOLDER) creates a build that itch.io can host from a plain zip.
    /// </summary>
    public static class GardenWebGLBuild
    {
        private const string DefaultOutput = "Build/WebGL";
        private const int WebWidth = 1280;
        private const int WebHeight = 720;
        private const string UnresolvedSymbolsArgument = "-sERROR_ON_UNDEFINED_SYMBOLS=0";

        [MenuItem("Garden/Build WebGL")]
        public static void Build()
        {
            string output = ReadArgument("-buildOutput") ?? DefaultOutput;
            // The face tracking package pulls in the App UI package, whose native syntax-highlighting
            // functions are never called by this game. Let the linker leave them unresolved.
            PlayerSettings.WebGL.emscriptenArgs = UnresolvedSymbolsArgument;
            PlayerSettings.productName = "OralQuest Garden 3D";
            PlayerSettings.defaultWebScreenWidth = WebWidth;
            PlayerSettings.defaultWebScreenHeight = WebHeight;
            PlayerSettings.runInBackground = true;
            // itch.io serves plain files: a compressed build needs server headers it may not send.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            // Faster code in the browser; the build takes longer, which is fine for a release.
            UnityEditor.WebGL.UserBuildSettings.codeOptimization = UnityEditor.WebGL.WasmCodeOptimization.RuntimeSpeed;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { GardenSceneBuilder.ScenePath },
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log("WebGL build result: " + report.summary.result + ", size " + report.summary.totalSize);
            if (Application.isBatchMode)
                EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        private static string ReadArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name)
                    return args[i + 1];
            return null;
        }
    }
}
