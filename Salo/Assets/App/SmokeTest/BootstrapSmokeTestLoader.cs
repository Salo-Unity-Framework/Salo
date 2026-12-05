using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class BootstrapSmokeTestLoader : BootstrapResourceLoaderBase
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;
    [SerializeField] private AssetReferenceGameObject prefabReference;

    public override async UniTask LoadAsync()
    {
        // Saved data loads before the bootstrap loaders, so this shows the last run's value
        SmokeTestLogger.LogInfo($"Saved value seen by a bootstrap loader: \"{smokeTestRuntimeData.PersistedString}\"");

        if (SmokeTestSwitches.ThrowInBootstrap)
        {
            throw new InvalidOperationException("Thrown on purpose by -throwInBootstrap");
        }

        var handle = prefabReference.LoadAssetAsync();

        // Await the Task, not the handle. Awaiting the handle throws if the load fails
        await handle.Task.AsUniTask();

        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            SmokeTestLogger.LogFailed($"Bootstrap prefab load: {handle.OperationException?.Message}");
            return;
        }

        // Never released, so the prefab stays loaded for the app's lifetime. This component
        // is destroyed after bootstrap, so the result goes on RuntimeData
        smokeTestRuntimeData.BootstrapLoadedObject = handle.Result;
        SmokeTestLogger.LogPassed($"Bootstrap prefab loaded: {handle.Result.name}");
    }
}
