using Salo.Infrastructure;
using UnityEngine;

public class BootstrapSmokeTest : MonoBehaviour
{
    [SerializeField] private SceneLoadRuntimeDataSO sceneLoadRuntimeData;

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
