using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This bootstrapped system loads saved data, then bootstrapped resources.
    /// AppBootstrap runs its LoadAsync method during the bootstrap. Loaders
    /// in BootstrapScene register themselves in OnEnable, as it loads.
    /// </summary>
    public class BootstrapResourceManager : StaticInstanceOf<BootstrapResourceManager>
    {
        public async UniTask LoadAsync()
        {
            // Saved data loads before any loader runs, so loaders can use it.
            // It's here rather than in AppBootstrap, because an override of
            // bootstrapAsync() that skips base still calls this method
            await DataPersistenceManager.Instance.LoadAllAsync();

            var loaders = InfrastructureSOHolder.Instance.BootstrapRuntimeData.BootstrapResourceLoaders;
            int actualLoaderCount = 0;

            for (int i = 0; i < loaders.Count; i++)
            {
                if (null == loaders[i]) continue; // Avoid invalid tasks

                // Start the loader in the next frame if earlier
                // loaders have used up this frame's budget
                await FrameLoadBudgeter.YieldIfSpentAsync();

                // Wait for each loader to complete before moving to the next one.
                // This allows loaders to batch loading across multiple frames.
                await loaders[i].LoadAsync();
                actualLoaderCount++;
            }

            Debug.Log($"Bootstrap resource loading complete. Processed {actualLoaderCount}/{loaders.Count} loaders. Removing loader components...");

            // Remove loader components to save resources
            for (int i = loaders.Count - 1; i >= 0; i--)
            {
                Destroy(loaders[i]); // Destroy the component, not the game object
            }
        }
    }
}
