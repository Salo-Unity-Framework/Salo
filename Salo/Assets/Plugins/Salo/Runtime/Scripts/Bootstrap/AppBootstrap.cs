using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This exists on the AppBootstrap prefab. This script takes over the app flow during bootstrapping.
    /// It starts from its Start method and ends when it calls FirstSceneLoadRequested, or
    /// BootstrapFailed if bootstrapAsync() throws. Framework users may subclass this to
    /// override bootstrapAsync() to implement their own bootstrap logic.
    /// </summary>
    public class AppBootstrap : MonoBehaviour
    {
        // This is the entry point of the bootstrap flow
        private void Start()
        {
            runBootstrapAsync().Forget();
        }

        // bootstrapAsync() is awaited here, not guarded inside it, so the catch
        // also covers overrides that don't call base.bootstrapAsync()
        private async UniTaskVoid runBootstrapAsync()
        {
            try
            {
                await bootstrapAsync();
            }
            catch (Exception exception)
            {
                // A loader or an override threw, so the first scene may never be requested. Report
                // it so the game can show an error instead of staying in BootstrapScene
                Debug.LogException(exception);
                SceneLoadEvents.BootstrapFailed();
            }
        }

        // Override this to add your own bootstrap logic. For steps that go first, do them,
        // then call base.bootstrapAsync(). For steps between the loading and the first
        // scene request, don't call base: repeat its two lines, with yours between
        protected virtual async UniTask bootstrapAsync()
        {
            // Check entitlement etc

            // Play splash media

            // Load saved data, then bootstrapped resources
            await BootstrapResourceManager.Instance.LoadAsync();

            SceneLoadEvents.FirstSceneLoadRequested();
        }
    }
}
