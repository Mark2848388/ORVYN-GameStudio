using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ORVYNBuild
{
    public static void Build()
    {
        RaceSceneBuilder.CreateScene();
        string target = EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android ? "Android" : "Windows";
        string folder = Path.GetFullPath(Path.Combine("Builds", target));
        Directory.CreateDirectory(folder);
        string output = target == "Android" ? Path.Combine(folder, "ORVYN-Racing.apk") : Path.Combine(folder, "ORVYN-Racing.exe");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/RacingCircuit.unity" },
            locationPathName = output,
            target = EditorUserBuildSettings.activeBuildTarget,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("ORVYN build failed: " + report.summary.result + " / " + report.summary.totalErrors + " errors");
        Debug.Log("ORVYN build succeeded: " + output);
    }
}
