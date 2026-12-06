using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This bootstrapped system loads and unloads resources for Major scenes. It is used
    /// by SceneLoadManager. ResourceLoaders will register themselves during scene load
    /// to be used by this class. This is different from BootstrapResourceLoader,
    /// which is meant only for loading during bootstrap.
    /// </summary>
    public class SceneResourceManager : StaticInstanceOf<SceneResourceManager>
    {
        // Run the load method on registered loaders. Called by SceneLoadManager
        public async UniTask LoadAsync()
        {
            // Note: Loaders register themselves to the SceneLoadRuntimeData asset's SceneResourceLoaders in OnEnable

            var loaders = InfrastructureSOHolder.Instance.SceneLoadRuntimeData.SceneResourceLoaders;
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

            Debug.Log($"Scene resource loading complete. Processed {actualLoaderCount}/{loaders.Count} loaders");
        }

        // Run the unload method on registered loaders. Called by SceneLoadManager
        public async UniTask UnloadAsync()
        {
            var loaders = InfrastructureSOHolder.Instance.SceneLoadRuntimeData.SceneResourceLoaders;
            var tasks = new UniTask[loaders.Count];

            for (int i = 0; i < tasks.Length; i++)
            {
                if (null == loaders[i]) continue;
                tasks[i] = loaders[i].UnloadAsync();
            }

            await UniTask.WhenAll(tasks);

            // NOTE: Loaders unregister themselves in OnDisable when their scene unloads

            Debug.Log($"Scene resource unloading complete. Processed {tasks.Length}/{loaders.Count} loaders");
        }
    }
}
