using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// Base class for Scene resource loaders. A loader registers itself with
    /// SceneLoadRuntimeData in OnEnable and unregisters in OnDisable, so a
    /// loader that's disabled when its scene loads or unloads isn't run.
    /// </summary>
    public abstract class SceneResourceLoaderBase : MonoBehaviour
    {
        protected virtual void OnEnable()
        {
            if (!InfrastructureSOHolder.HasInstance)
            {
                Debug.LogError($"Can't register scene resource loader {name}: InfrastructureSOHolder isn't loaded. Was the scene played without bootstrapping?");
            }
            else
            {
                InfrastructureSOHolder.Instance.SceneLoadRuntimeData.SceneResourceLoaders.Add(this);
            }
        }

        protected virtual void OnDisable()
        {
            // The holder can be destroyed first when the app quits or Play mode exits
            if (InfrastructureSOHolder.HasInstance)
            {
                InfrastructureSOHolder.Instance.SceneLoadRuntimeData.SceneResourceLoaders.Remove(this);
            }
        }

        // Should be implemented as async methods
        public abstract UniTask LoadAsync();
        public abstract UniTask UnloadAsync();
    }
}
