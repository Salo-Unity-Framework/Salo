using UnityEngine;

/// <summary>
/// Placed on the bootstrapped SmokeTestManager prefab, this logs
/// details of the running build so that runs can be compared.
/// </summary>
public class SmokeTestBuildInfo : MonoBehaviour
{
    // The Editor always runs Mono, whatever backend the build target uses
#if UNITY_EDITOR || !ENABLE_IL2CPP
    private const string SCRIPTING_BACKEND = "Mono";
#else
    private const string SCRIPTING_BACKEND = "IL2CPP";
#endif

    // Assert calls are compiled out when UNITY_ASSERTIONS isn't defined
#if UNITY_ASSERTIONS
    private const string ASSERTIONS = "assertions on";
#else
    private const string ASSERTIONS = "assertions off";
#endif

    private void Awake()
    {
        var buildType = Debug.isDebugBuild ? "development" : "release";
        SmokeTestLogger.LogInfo($"Unity {Application.unityVersion}, {Application.platform}, {SCRIPTING_BACKEND}, {buildType}, {ASSERTIONS}, version {Application.version}");
    }
}
