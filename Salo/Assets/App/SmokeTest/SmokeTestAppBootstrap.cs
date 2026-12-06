using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;

public class SmokeTestAppBootstrap : AppBootstrap
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;

    protected override async UniTask bootstrapAsync()
    {
        // Not calling base.bootstrapAsync() since we want to insert logic
        // between resource loading and the request for first scene load.

        if (SmokeTestSwitches.CorruptSave)
        {
            corruptSave();
        }

        await BootstrapResourceManager.Instance.LoadAsync();

        // Check if bootstrap resource loaded
        if (null == smokeTestRuntimeData.BootstrapLoadedObject)
        {
            SmokeTestLogger.LogFailed("Bootstrap prefab missing after bootstrap loading");
        }
        else
        {
            SmokeTestLogger.LogPassed($"Bootstrap prefab available in BootstrapScene: {smokeTestRuntimeData.BootstrapLoadedObject.name}");
        }

        SceneLoadEvents.FirstSceneLoadRequested();
    }

    // Overwrites the save with text that isn't JSON, before it loads. Salo should
    // raise DataLoadFailed and leave the save alone, so later runs fail to
    // load it too, until SmokeTestScene's Save! button overwrites it
    private void corruptSave()
    {
        var persistor = InfrastructureSOHolder.Instance.DataPersistenceConfig.DataPersistor;
        persistor.TryWriteString(nameof(SmokeTestRuntimeDataSO), "{ not JSON"); // The key is the class name
        SmokeTestLogger.LogInfo("Saved data corrupted by -corruptSave");
    }
}
