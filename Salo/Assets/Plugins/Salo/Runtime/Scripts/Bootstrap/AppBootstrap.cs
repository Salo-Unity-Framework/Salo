using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This exists on the AppBootstrap prefab. This script takes over the app flow during bootstrapping.
    /// It starts from its Start method and ends when it calls FirstSceneLoadRequested, or
    /// BootstrapFailed if bootstrap() throws. Framework users may subclass this to
    /// override bootstrap() to implement their own bootstrap logic.
    /// </summary>
    public class AppBootstrap : MonoBehaviour
    {
        // This is the entry point of the bootstrap flow
        private void Start()
        {
            runBootstrap().Forget();
        }

        // bootstrap() is awaited here rather than guarded inside it, so the
        // catch also covers overrides that don't call base.bootstrap()
        private async UniTaskVoid runBootstrap()
        {
            try
            {
                await bootstrap();
            }
            catch (Exception exception)
            {
                // A loader or an override threw, so the first scene may never be requested. Report
                // it so the game can show an error instead of staying in BootstrapScene
                Debug.LogException(exception);
                SceneLoadEvents.BootstrapFailed();
            }
        }

        // Override this to add your own bootstrap logic. DOn't forget to call base.bootstrap();
        protected virtual async UniTask bootstrap()
        {
            // Check entitlement etc

            // Play splash media

            // Load bootstrapped resources
            await BootstrapResourceManager.Instance.Load();

            SceneLoadEvents.FirstSceneLoadRequested();
        }
    }
}
