using System.IO;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds the active build profile into its own folder
/// </summary>
public static class SmokeTestBuilder
{
    // Relative to the Unity project folder (<repo>/Salo), so this is the
    // Builds folder next to the repo, and builds never show up in git
    private const string BUILDS_FOLDER = "../../Builds";

    [MenuItem("Salo/Smoke Test/Build Active Profile")]
    private static void BuildActiveProfile()
    {
        var profile = BuildProfile.GetActiveBuildProfile();

        // A platform profile, such as the plain Windows one, isn't an asset and has no name to build into
        if (null == profile)
        {
            Debug.LogError("Activate one of the custom build profiles in File > Build Profiles first");
            return;
        }

        var buildTarget = EditorUserBuildSettings.activeBuildTarget;
        var extension = buildTarget switch
        {
            BuildTarget.StandaloneWindows64 => ".exe",
            BuildTarget.Android => ".apk",
            _ => null,
        };

        if (extension == null)
        {
            Debug.LogError($"No output file type set for {buildTarget}");
            return;
        }

        var options = new BuildPlayerWithProfileOptions
        {
            buildProfile = profile,
            locationPathName = Path.GetFullPath(Path.Combine(BUILDS_FOLDER, profile.name, PlayerSettings.productName + extension)),
        };

        var buildReport = BuildPipeline.BuildPlayer(options);
        var summary = buildReport.summary;

        if (summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"{profile.name} build {summary.result} with {summary.totalErrors} errors");
            return;
        }

        Debug.Log($"{profile.name} built to {summary.outputPath}");
        EditorUtility.RevealInFinder(summary.outputPath);
    }
}
