using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;

public class SmokeTestAppBootstrap : AppBootstrap
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;

    protected override async UniTaskVoid bootstrap()
    {
        // Not calling base.bootstrap() since we want to insert logic between
        // resource loading and the request for first scene load.

        await BootstrapResourceManager.Instance.Load();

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
}
