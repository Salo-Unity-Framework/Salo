using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SceneSmokeTestLoader : SceneResourceLoaderBase
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;
    [SerializeField] private AssetReferenceGameObject prefabReference;

    private AsyncOperationHandle loadedHandle;

    public override async UniTask Load()
    {
        var handle = prefabReference.LoadAssetAsync();

        // Await the Task, not the handle. Awaiting the handle throws if the load fails
        await handle.Task.AsUniTask();

        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            SmokeTestLogger.LogFailed($"SmokeTestScene prefab load: {handle.OperationException?.Message}");
            return;
        }

        // Should be released in Unload
        loadedHandle = handle;
        smokeTestRuntimeData.SceneLoadedObject = handle.Result;
        SmokeTestLogger.LogPassed($"SmokeTestScene prefab loaded: {handle.Result.name}");

        BootstrapSmokeTest.SceneLoadedObject = handle.Result; // to check unload in next scene
    }

    public override UniTask Unload()
    {
        smokeTestRuntimeData.SceneLoadedObject = null;

        // TODO: Check if this unloads
        if (loadedHandle.IsValid()) Addressables.Release(loadedHandle);
        return UniTask.CompletedTask;
    }
}
