using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Salo.Infrastructure
{
    /// <summary>
    /// Extensions for loading through Addressables references
    /// </summary>
    public static class AddressablesExtensions
    {
        /// <summary>
        /// Loads the referenced prefab and gives its T component, or null if the load fails. Use
        /// it for a ComponentReference from the Addressables sample, instead of the sample's
        /// own LoadAssetAsync(). If the prefab's bundle can't load, that one never
        /// finishes, so a loader awaiting it hangs the scene load. It also throws
        /// if the key isn't in the catalog, and only its ReleaseInstance(handle)
        /// frees the prefab. This loads the prefab as a GameObject, so a failed
        /// load just fails, and the reference is released with ReleaseAsset()
        /// </summary>
        public static async UniTask<T> LoadComponentAsync<T>(this AssetReference reference)
        {
            var handle = reference.LoadAssetAsync<GameObject>();

            // Invalid if the reference is still loaded. Addressables logs that as an error
            if (!handle.IsValid()) return default;

            await handle.Task.AsUniTask();
            return handle.Status == AsyncOperationStatus.Succeeded ? handle.Result.GetComponent<T>() : default;
        }
    }
}
