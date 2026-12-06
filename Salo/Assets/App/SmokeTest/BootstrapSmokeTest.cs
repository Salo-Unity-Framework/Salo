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
        SceneLoadEvents.OnMajorSceneChanging += handleMajorSceneChanging;
        SceneLoadEvents.OnMajorSceneLoadFailed += handleMajorSceneLoadFailed;
        SceneLoadEvents.OnBootstrapFailed += handleBootstrapFailed;
        DataPersistenceEvents.OnDataLoadFailed += handleDataLoadFailed;
    }

    private void OnDisable()
    {
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
        SceneLoadEvents.OnMajorSceneChanging -= handleMajorSceneChanging;
        SceneLoadEvents.OnMajorSceneLoadFailed -= handleMajorSceneLoadFailed;
        SceneLoadEvents.OnBootstrapFailed -= handleBootstrapFailed;
        DataPersistenceEvents.OnDataLoadFailed -= handleDataLoadFailed;
    }

    private void Start()
    {
        SmokeTestLogger.LogPassed("BootstrapScene Start called");
    }

    private void handleSceneReady()
    {
        SmokeTestLogger.LogPassed($"SceneReady: {sceneLoadRuntimeData.LoadedScene.name}");
    }

    private void handleMajorSceneChanging()
    {
        SmokeTestLogger.LogPassed("MajorSceneChanging");
    }

    // The failure events are expected only in a run with the switch that causes them

    private void handleMajorSceneLoadFailed(string failureReason)
    {
        if (SmokeTestSwitches.LoadMissingScene)
        {
            SmokeTestLogger.LogPassed($"MajorSceneLoadFailed: {failureReason}");

            // A failed load shouldn't block the next one. The title scene is SmokeTestScene
            SceneLoadEvents.TitleSceneLoadRequested();
        }
        else
        {
            SmokeTestLogger.LogFailed($"MajorSceneLoadFailed: {failureReason}");
        }
    }

    private void handleBootstrapFailed()
    {
        if (SmokeTestSwitches.ThrowInBootstrap)
        {
            SmokeTestLogger.LogPassed("BootstrapFailed");
        }
        else
        {
            SmokeTestLogger.LogFailed("BootstrapFailed");
        }
    }

    private void handleDataLoadFailed(string soName)
    {
        if (SmokeTestSwitches.CorruptSave)
        {
            SmokeTestLogger.LogPassed($"DataLoadFailed: {soName}");
        }
        else
        {
            SmokeTestLogger.LogFailed($"DataLoadFailed: {soName}");
        }
    }
}
