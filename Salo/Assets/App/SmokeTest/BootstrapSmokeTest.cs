using Salo.Infrastructure;
using UnityEngine;

public class BootstrapSmokeTest : MonoBehaviour
{
    [SerializeField] private SceneLoadRuntimeDataSO sceneLoadRuntimeData;

    // Reference to scene loaded object - will be assigned in one scene,
    // unloaded, and checked in another to test its unload status
    public static GameObject SceneLoadedObject { get; set; }

    private void OnEnable()
    {
        SceneLoadEvents.OnSceneReady += handleSceneReady;
    }

    private void OnDisable()
    {
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
    }

    private void Start()
    {
        SmokeTestLogger.LogPassed("BootstrapScene Start called");
    }

    private void handleSceneReady()
    {
        SmokeTestLogger.LogPassed($"SceneReady: {sceneLoadRuntimeData.LoadedScene.name}");
    }
}
