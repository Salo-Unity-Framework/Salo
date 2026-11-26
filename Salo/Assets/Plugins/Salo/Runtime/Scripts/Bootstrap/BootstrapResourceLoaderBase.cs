using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// Base class for Bootstrap resource loaders. A loader registers itself with
    /// BootstrapRuntimeData in OnEnable and unregisters in OnDisable, so
    /// a loader that's disabled during the bootstrap won't be run.
    /// </summary>
    public abstract class BootstrapResourceLoaderBase : MonoBehaviour
    {
        protected virtual void OnEnable()
        {
            InfrastructureSOHolder.Instance.BootstrapRuntimeData.BootstrapResourceLoaders.Add(this);
        }

        protected virtual void OnDisable()
        {
            // The holder can be destroyed first when the app quits or Play mode exits
            if (InfrastructureSOHolder.HasInstance)
            {
                InfrastructureSOHolder.Instance.BootstrapRuntimeData.BootstrapResourceLoaders.Remove(this);
            }
        }

        // Should be implemented as an async method
        public abstract UniTask LoadAsync();
    }
}
