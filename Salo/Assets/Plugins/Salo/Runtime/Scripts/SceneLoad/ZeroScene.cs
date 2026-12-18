using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Salo.Infrastructure
{
    /// <summary>
    /// The purpose of the ZeroScene scene is to act as the only scene in
    /// the build list and to load up BootstrapScene. BootstrapScene
    /// cannot be in the build list since it contains Addressables
    /// and therefore must be an Addressable too to avoid
    /// asset duplication.
    /// </summary>
    public class ZeroScene : MonoBehaviour
    {
        [SerializeField] private SceneReference bootstrapScene;

        private void Start()
        {
            loadBootstrapSceneAsync().Forget();
        }

        private async UniTaskVoid loadBootstrapSceneAsync()
        {
            // Since Unity 6.6, the Hierarchy window logs 'manager != NULL'
            // errors if it restores its view state while BootstrapScene
            // is still loading. Builds, with no Hierarchy, don't wait
            if (Application.isEditor) await UniTask.NextFrame();

            var handle = bootstrapScene.LoadSceneAsync();
            await handle.Task.AsUniTask();

            // A Single load unloads ZeroScene once it succeeds, so only
            // a failed load still has this component around to log it
            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to load BootstrapScene. RuntimeKey: {bootstrapScene.RuntimeKey}");
            }
        }
    }
}
